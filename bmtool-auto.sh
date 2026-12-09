#!/bin/bash
# Automated Firefox Migration Tool - Linux/macOS
# No prompts, no manual setup required

# Auto-configure terminal environment
export LANG=en_US.UTF-8
export LC_ALL=en_US.UTF-8

# Auto-detect terminal capabilities
if [[ "$TERM_PROGRAM" == "vscode" ]]; then
    echo "🔧 Detected VS Code terminal - optimizing..."
elif [[ -n "$WT_SESSION" ]]; then
    echo "🔧 Detected Windows Terminal - optimizing..."
elif [[ "$TERM" == *"xterm"* ]]; then
    echo "🔧 Detected modern terminal - optimizing..."
fi

# Run the tool with all arguments passed through
./bmtool "$@"

# Auto-exit with proper error code
exit $?