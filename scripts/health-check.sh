
#!/usr/bin/env bash

set -Eeuo pipefail

# Configuration
SERVICE="nginx"
URL="http://localhost"

# Project directories
SCRIPT_DIR="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_DIR="$(dirname "$SCRIPT_DIR")"

LOG_DIR="$PROJECT_DIR/logs"
LOG_FILE="$LOG_DIR/health-check.log"

# Create log directory
mkdir -p "$LOG_DIR"

# Global error counter
CHECKS_FAILED=0

# Logging function
log() {
    local message="$1"

    echo "[$(date '+%Y-%m-%d %H:%M:%S')] $message" \
        | tee -a "$LOG_FILE"
}

# Check Linux service
check_service() {
    log "Checking service: $SERVICE"

    if systemctl is-active --quiet "$SERVICE"; then
        log "SUCCESS: $SERVICE is running."
    else
        log "ERROR: $SERVICE is not running."
        CHECKS_FAILED=1
    fi
}

# Check HTTP availability
check_http() {
    log "Checking HTTP endpoint: $URL"

    if curl --silent --fail --output /dev/null \
        --max-time 5 "$URL"; then

        log "SUCCESS: HTTP endpoint is available."
    else
        log "ERROR: HTTP endpoint is unavailable."
        CHECKS_FAILED=1
    fi
}

# Main execution
log "Starting health check..."

check_service
check_http

if [ "$CHECKS_FAILED" -eq 0 ]; then
    log "FINAL RESULT: ALL CHECKS PASSED."
else
    log "FINAL RESULT: HEALTH CHECK FAILED."
fi

log "Health check completed."

exit "$CHECKS_FAILED"
