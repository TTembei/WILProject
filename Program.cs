using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using WMVCS_ST10484249.Data;
using WMVCS_ST10484249.Models;
using WMVCS_ST10484249.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Configure Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Password settings
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 8;
    options.Password.RequiredUniqueChars = 1;

    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // User settings
    options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
    options.User.RequireUniqueEmail = true;

    // SignIn settings
    options.SignIn.RequireConfirmedEmail = false;
    options.SignIn.RequireConfirmedPhoneNumber = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Configure JWT Authentication
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.ASCII.GetBytes(jwtSettings["Key"]!);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = IdentityConstants.ApplicationScheme;
    options.DefaultSignInScheme = IdentityConstants.ApplicationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidateAudience = true,
        ValidAudience = jwtSettings["Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Add Controllers with JSON options
builder.Services.AddControllersWithViews()
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
        options.SerializerSettings.DateFormatHandling = Newtonsoft.Json.DateFormatHandling.IsoDateFormat;
        // Use CamelCase contract resolver for JSON serialization
        options.SerializerSettings.ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver();
    });

builder.Services.AddControllers(options =>
{
    // Configure model binding to be more flexible
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
})
.AddNewtonsoftJson(options =>
{
    options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
    options.SerializerSettings.DateFormatHandling = Newtonsoft.Json.DateFormatHandling.IsoDateFormat;
    // Use CamelCase contract resolver for JSON serialization
    options.SerializerSettings.ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver();
});

// Add Razor Pages services
builder.Services.AddRazorPages();

// Add Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo 
    { 
        Title = "WMVCS API", 
        Version = "v1",
        Description = "Watershed Management & Volunteer Coordination System API"
    });

    // Add JWT authentication to Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Rate limiting can be added later with appropriate package

// Add Application Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ISyncService, SyncService>();
builder.Services.AddScoped<IClientDetectionService, ClientDetectionService>();
builder.Services.AddScoped<IResponseService, ResponseService>();

// Add AutoMapper
builder.Services.AddAutoMapper(typeof(Program));

// Add SignalR for real-time notifications
builder.Services.AddSignalR();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "WMVCS API V1");
        c.RoutePrefix = "api-docs";
    });
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseCors("AllowAll");

// API endpoints now support both JSON and form-encoded data

app.UseAuthentication();
app.UseAuthorization();

// app.UseRateLimiter(); // Enable when rate limiting package is available

// Map API routes
app.MapControllers();

// Map default MVC routes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

// Seed initial data
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        
        // Ensure database is created
        await context.Database.EnsureCreatedAsync();
        
        // Seed roles
        await SeedRolesAsync(roleManager);
        
        // Seed admin user
        await SeedAdminUserAsync(userManager);
        
        // Seed test data
        await SeedTestDataAsync(context, userManager);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

app.Run();

// Seed roles
async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
{
    string[] roles = { "Admin", "ProjectManager", "FieldOfficer", "Volunteer", "Viewer" };
    
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }
}

// Seed admin user
async Task SeedAdminUserAsync(UserManager<ApplicationUser> userManager)
{
    var adminEmail = "admin@wmvcs.com";
    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    
    if (adminUser == null)
    {
        adminUser = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            FirstName = "System",
            LastName = "Administrator",
            Role = UserRole.Admin,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        
        var result = await userManager.CreateAsync(adminUser, "Admin@123");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
}

// Seed test data for demonstrations
async Task SeedTestDataAsync(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
{
    // Check if data already exists
    if (context.Projects.Any())
    {
        return;
    }

    var adminUser = await userManager.FindByEmailAsync("admin@wmvcs.com");
    if (adminUser == null) return;

    var now = DateTime.UtcNow;

    // Create test projects
    var projects = new List<Project>
    {
        new Project
        {
            Title = "River Water Quality Monitoring",
            Description = "Comprehensive water quality monitoring program for the main river system",
            Objectives = "Monitor water quality parameters, track trends, ensure environmental compliance",
            StartDate = new DateTime(2024, 1, 1),
            EndDate = new DateTime(2024, 12, 31),
            Status = ProjectStatus.Active,
            Location = "Main River System",
            CreatedBy = adminUser.Id,
            CreatedAt = now
        },
        new Project
        {
            Title = "Wetland Conservation Project",
            Description = "Protection and restoration of critical wetland habitats",
            Objectives = "Protect wetland ecosystems, restore degraded areas, monitor biodiversity",
            StartDate = new DateTime(2024, 2, 1),
            EndDate = new DateTime(2024, 11, 30),
            Status = ProjectStatus.Active,
            Location = "Wetland Preserve",
            CreatedBy = adminUser.Id,
            CreatedAt = now
        },
        new Project
        {
            Title = "Community Education Initiative",
            Description = "Educational programs for local communities about watershed protection",
            Objectives = "Educate public, promote conservation, build community awareness",
            StartDate = new DateTime(2024, 3, 1),
            EndDate = new DateTime(2024, 10, 31),
            Status = ProjectStatus.Active,
            Location = "Community Centers",
            CreatedBy = adminUser.Id,
            CreatedAt = now
        }
    };

    context.Projects.AddRange(projects);
    await context.SaveChangesAsync();

    // Create test users for different roles - EXPANDED
    var usersToCreate = new List<(string email, string firstName, string lastName, UserRole role, string password)>
    {
        // Project Managers
        ("pm@wmvcs.com", "Alice", "Project", UserRole.ProjectManager, "Pm@12345"),
        ("pm2@wmvcs.com", "Bob", "Manager", UserRole.ProjectManager, "Pm@12345"),
        
        // Field Officers
        ("fo1@wmvcs.com", "Charlie", "Field", UserRole.FieldOfficer, "Fo@12345"),
        ("fo2@wmvcs.com", "Diana", "Officer", UserRole.FieldOfficer, "Fo@12345"),
        ("fo3@wmvcs.com", "Edward", "Supervisor", UserRole.FieldOfficer, "Fo@12345"),
        
        // Volunteers (10 total)
        ("volunteer1@wmvcs.com", "John", "Smith", UserRole.Volunteer, "Vol@12345"),
        ("volunteer2@wmvcs.com", "Sarah", "Johnson", UserRole.Volunteer, "Vol@12345"),
        ("volunteer3@wmvcs.com", "Mike", "Williams", UserRole.Volunteer, "Vol@12345"),
        ("volunteer4@wmvcs.com", "Emily", "Brown", UserRole.Volunteer, "Vol@12345"),
        ("volunteer5@wmvcs.com", "David", "Jones", UserRole.Volunteer, "Vol@12345"),
        ("volunteer6@wmvcs.com", "Lisa", "Garcia", UserRole.Volunteer, "Vol@12345"),
        ("volunteer7@wmvcs.com", "James", "Miller", UserRole.Volunteer, "Vol@12345"),
        ("volunteer8@wmvcs.com", "Maria", "Davis", UserRole.Volunteer, "Vol@12345"),
        ("volunteer9@wmvcs.com", "Robert", "Rodriguez", UserRole.Volunteer, "Vol@12345"),
        ("volunteer10@wmvcs.com", "Jennifer", "Martinez", UserRole.Volunteer, "Vol@12345"),
        
        // Viewers
        ("viewer@wmvcs.com", "Read-Only", "Viewer", UserRole.Viewer, "View@12345"),
        ("viewer2@wmvcs.com", "Audit", "User", UserRole.Viewer, "View@12345")
    };

    var createdUsers = new List<ApplicationUser> { adminUser };

    foreach (var (email, firstName, lastName, role, password) in usersToCreate)
    {
        var existingUser = await userManager.FindByEmailAsync(email);
        if (existingUser == null)
        {
            var newUser = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                Role = role,
                IsActive = true,
                CreatedAt = now
            };

            var result = await userManager.CreateAsync(newUser, password);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(newUser, role.ToString());
                createdUsers.Add(newUser);
            }
        }
        else
        {
            createdUsers.Add(existingUser);
        }
    }

    // Create volunteers for all volunteer users
    var volunteers = new List<Volunteer>();
    var volunteerUsers = createdUsers.Where(u => u.Role == UserRole.Volunteer || u.Role == UserRole.FieldOfficer).ToList();

    for (int i = 0; i < volunteerUsers.Count; i++)
    {
        var user = volunteerUsers[i];
        // Expanded skills and availability for more realistic diversity
        var skills = new[] { 
            "Water Testing, Data Collection, GPS Navigation",
            "Education, Community Outreach, Public Speaking",
            "Equipment Maintenance, Training, Technical Support",
            "Photography, Documentation, Report Writing",
            "First Aid, Safety Procedures, Risk Assessment",
            "Mapping, GIS, Data Analysis",
            "Species Identification, Ecology, Environmental Science",
            "Social Media, Marketing, Content Creation",
            "Volunteer Coordination, Leadership, Team Building",
            "Language Translation, Community Liaison, Cross-Cultural Communication"
        };
        var availability = new[] { 
            "Weekends only", 
            "Weekdays 9am-5pm", 
            "Flexible - anytime",
            "Evenings and weekends",
            "Monday, Wednesday, Friday",
            "Tuesday, Thursday, Saturday",
            "Sunday only",
            "Weekday mornings",
            "Part-time - 10 hours/week",
            "On-call availability"
        };
        var emergencyContacts = new[] { 
            "Jane Smith - 555-0102 - Spouse",
            "Mike Johnson - 555-0202 - Parent", 
            "Lisa Brown - 555-0302 - Partner",
            "Tom Wilson - 555-0402 - Friend",
            "Amy Chen - 555-0502 - Sibling",
            "Kevin Davis - 555-0602 - Spouse",
            "Rachel Green - 555-0702 - Parent",
            "Chris Lee - 555-0802 - Friend",
            "Pat Taylor - 555-0902 - Partner",
            "Sam Nguyen - 555-1002 - Sibling"
        };

        volunteers.Add(new Volunteer
        {
            UserId = user.Id,
            Skills = skills[i % skills.Length],
            Availability = availability[i % availability.Length],
            EmergencyContact = emergencyContacts[i % emergencyContacts.Length],
            Notes = $"Active volunteer - {user.Role} with specialized skills in environmental monitoring",
            CreatedAt = now
        });
    }

    context.Volunteers.AddRange(volunteers);
    await context.SaveChangesAsync();

    // Create test events
    var events = new List<Event>
    {
        new Event
        {
            ProjectId = projects[0].ProjectId,
            Title = "Monthly Water Sampling",
            Description = "Regular monthly water quality sampling event",
            EventDate = new DateTime(2025, 2, 15, 9, 0, 0),
            EndDate = new DateTime(2025, 2, 15, 12, 0, 0),
            MeetPoint = "Main River Bridge",
            Capacity = 20,
            Status = EventStatus.Scheduled,
            RequiredEquipment = "Water testing kit, GPS device, camera",
            Instructions = "Meet at bridge at 9 AM. Bring water bottles and snacks.",
            CreatedBy = adminUser.Id,
            CreatedAt = now
        },
        new Event
        {
            ProjectId = projects[0].ProjectId,
            Title = "Equipment Training Session",
            Description = "Training volunteers on water testing equipment",
            EventDate = new DateTime(2025, 2, 20, 10, 0, 0),
            EndDate = new DateTime(2025, 2, 20, 15, 0, 0),
            MeetPoint = "Community Center",
            Capacity = 15,
            Status = EventStatus.Scheduled,
            RequiredEquipment = "Training materials, sample equipment",
            Instructions = "Hands-on training session. No prior experience required.",
            CreatedBy = adminUser.Id,
            CreatedAt = now
        },
        new Event
        {
            ProjectId = projects[1].ProjectId,
            Title = "Wetland Cleanup Day",
            Description = "Community cleanup of wetland area",
            EventDate = new DateTime(2025, 3, 10, 8, 0, 0),
            EndDate = new DateTime(2025, 3, 10, 16, 0, 0),
            MeetPoint = "Wetland Preserve Entrance",
            Capacity = 50,
            Status = EventStatus.Scheduled,
            RequiredEquipment = "Gloves, trash bags, water",
            Instructions = "Wear appropriate clothing and bring lunch.",
            CreatedBy = adminUser.Id,
            CreatedAt = now
        }
    };
    context.Events.AddRange(events);
    await context.SaveChangesAsync();

    // Create test samples from multiple volunteers
    var samples = new List<Sample>();
    if (volunteers.Count >= 3)
    {
        samples.AddRange(new[]
        {
            new Sample { ProjectId = projects[0].ProjectId, VolunteerId = volunteers[0].VolunteerId, Timestamp = new DateTime(2025, 1, 15, 10, 30, 0), Latitude = 40.7128, Longitude = -74.0060, PH = 7.2m, Temperature = 15.5m, Turbidity = 2.1m, Conductivity = 450.0m, Notes = "Clear water, good conditions", SyncStatus = SyncStatus.Synced, ClientGeneratedId = "CLIENT_001", CreatedAt = now },
            new Sample { ProjectId = projects[0].ProjectId, VolunteerId = volunteers[0].VolunteerId, Timestamp = new DateTime(2025, 1, 15, 11, 0, 0), Latitude = 40.7200, Longitude = -74.0000, PH = 7.0m, Temperature = 14.8m, Turbidity = 1.8m, Conductivity = 420.0m, Notes = "Slightly acidic, normal for area", SyncStatus = SyncStatus.Synced, ClientGeneratedId = "CLIENT_002", CreatedAt = now },
            new Sample { ProjectId = projects[0].ProjectId, VolunteerId = volunteers[1].VolunteerId, Timestamp = new DateTime(2025, 1, 15, 12, 0, 0), Latitude = 40.7050, Longitude = -74.0120, PH = 7.5m, Temperature = 16.2m, Turbidity = 3.2m, Conductivity = 480.0m, Notes = "Higher turbidity due to recent rain", SyncStatus = SyncStatus.Synced, ClientGeneratedId = "CLIENT_003", CreatedAt = now },
            new Sample { ProjectId = projects[1].ProjectId, VolunteerId = volunteers[0].VolunteerId, Timestamp = new DateTime(2025, 1, 20, 9, 0, 0), Latitude = 40.7500, Longitude = -74.0200, PH = 6.8m, Temperature = 18.0m, Turbidity = 1.5m, Conductivity = 400.0m, Notes = "Wetland sample - good quality", SyncStatus = SyncStatus.Synced, ClientGeneratedId = "CLIENT_004", CreatedAt = now },
            new Sample { ProjectId = projects[0].ProjectId, VolunteerId = volunteers[2].VolunteerId, Timestamp = new DateTime(2025, 1, 22, 14, 30, 0), Latitude = 40.7150, Longitude = -74.0080, PH = 7.1m, Temperature = 17.5m, Turbidity = 2.5m, Conductivity = 460.0m, Notes = "Afternoon sample, consistent readings", SyncStatus = SyncStatus.Synced, ClientGeneratedId = "CLIENT_005", CreatedAt = now }
        });
    }

    context.Samples.AddRange(samples);
    await context.SaveChangesAsync();

    // Create attendance records for events
    var attendances = new List<Attendance>();
    if (events.Count >= 3 && volunteers.Count >= 3)
    {
        attendances.AddRange(new[]
        {
            new Attendance { EventId = events[0].EventId, VolunteerId = volunteers[0].VolunteerId, Status = AttendanceStatus.Registered, Notes = "Registered for water sampling", CreatedAt = now },
            new Attendance { EventId = events[0].EventId, VolunteerId = volunteers[1].VolunteerId, Status = AttendanceStatus.Registered, Notes = "Confirmed attendance", CreatedAt = now },
            new Attendance { EventId = events[0].EventId, VolunteerId = volunteers[2].VolunteerId, Status = AttendanceStatus.CheckedOut, Notes = "Attended and completed sampling", CheckInTime = new DateTime(2025, 2, 15, 9, 15, 0), CheckOutTime = new DateTime(2025, 2, 15, 11, 45, 0), CreatedAt = now },
            new Attendance { EventId = events[1].EventId, VolunteerId = volunteers[0].VolunteerId, Status = AttendanceStatus.Registered, Notes = "Training session registration", CreatedAt = now },
            new Attendance { EventId = events[1].EventId, VolunteerId = volunteers[1].VolunteerId, Status = AttendanceStatus.CheckedOut, Notes = "Completed training", CheckInTime = new DateTime(2025, 2, 20, 10, 0, 0), CheckOutTime = new DateTime(2025, 2, 20, 14, 30, 0), CreatedAt = now },
            new Attendance { EventId = events[2].EventId, VolunteerId = volunteers[0].VolunteerId, Status = AttendanceStatus.Registered, Notes = "Looking forward to cleanup", CreatedAt = now },
            new Attendance { EventId = events[2].EventId, VolunteerId = volunteers[1].VolunteerId, Status = AttendanceStatus.Registered, Notes = "Registered for cleanup", CreatedAt = now },
            new Attendance { EventId = events[2].EventId, VolunteerId = volunteers[2].VolunteerId, Status = AttendanceStatus.Registered, Notes = "Will attend wetland cleanup", CreatedAt = now }
        });
    }

    context.Attendances.AddRange(attendances);
    await context.SaveChangesAsync();
}
