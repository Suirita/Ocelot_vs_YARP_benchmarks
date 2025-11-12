Start-Process powershell -ArgumentList "dotnet run --project ./BackendA/BackendA.csproj"
# Start-Process powershell -ArgumentList "dotnet run --project ./BackendB/BackendB.csproj"
Start-Process powershell -ArgumentList "dotnet run --project ./YARP/YARP.csproj"
Start-Process powershell -ArgumentList "dotnet run --project ./Ocelot/OcelotApi.csproj"
