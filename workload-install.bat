@echo off
echo Installing required workloads for WMVCS_ST10484249 solution...
echo.

echo Installing MAUI workloads...
dotnet workload install maui
if %errorlevel% neq 0 (
    echo Failed to install MAUI workload
    pause
    exit /b 1
)

echo Installing WebAssembly tools...
dotnet workload install wasm-tools-net8
if %errorlevel% neq 0 (
    echo Failed to install wasm-tools-net8 workload
    pause
    exit /b 1
)

echo Installing platform-specific workloads...
dotnet workload install android ios maccatalyst maui-windows
if %errorlevel% neq 0 (
    echo Failed to install platform workloads
    pause
    exit /b 1
)

echo.
echo All workloads installed successfully!
echo You can now build your solution without workload errors.
echo.
pause
