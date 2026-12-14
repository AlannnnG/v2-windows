package main

import "os/exec"

// CommandContext already terminates the Windows process on timeout.
func configureProcess(*exec.Cmd) {}
