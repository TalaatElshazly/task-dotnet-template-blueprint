#!/usr/bin/env bash
set -euo pipefail

echo "WorkflowBlobSha (.github/workflows/test.yml):"
git hash-object .github/workflows/test.yml

echo "TestsTreeSha (HEAD:tests):"
git rev-parse HEAD:tests
