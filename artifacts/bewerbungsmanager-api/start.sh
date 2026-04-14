#!/bin/bash
# Start .NET backend on port 5001
export PORT=5001
export ASPNETCORE_URLS="http://0.0.0.0:5001"
export ASPNETCORE_ENVIRONMENT="${ASPNETCORE_ENVIRONMENT:-Development}"
dotnet run --project /home/runner/workspace/artifacts/bewerbungsmanager-api/BewerbungsManager.csproj --no-launch-profile &
DOTNET_PID=$!

# Wait up to 30s for .NET to be ready
echo "Waiting for .NET app to start..."
for i in $(seq 1 30); do
  sleep 2
  if curl -sf http://127.0.0.1:5001/api/healthz >/dev/null 2>&1; then
    echo ".NET started"
    break
  fi
done

# Start the Node.js proxy on port 8080
export PORT=8080
export BACKEND_PORT=5001
exec node --enable-source-maps /home/runner/workspace/artifacts/api-server/dist/index.mjs
