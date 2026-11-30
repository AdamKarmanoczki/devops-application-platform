
#!/usr/bin/env bash

set -euo pipefail

echo "Initializing DevOps project structure..."

mkdir -p src/MonitoringApi
mkdir -p tests/MonitoringApi.Tests
mkdir -p docker
mkdir -p .github/workflows
mkdir -p infrastructure/terraform
mkdir -p kubernetes
mkdir -p monitoring/grafana
mkdir -p docs/screenshots

echo "Project structure created successfully!"
