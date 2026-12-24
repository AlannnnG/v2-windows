//go:build !windows

package platform

import "os/exec"

// OpenBrowser opens the address in the default web browser.
func OpenBrowser(address string) { _ = exec.Command(Opener, address).Start() }
