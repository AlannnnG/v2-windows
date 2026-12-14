//go:build !windows

package platform

import "os/exec"

func OpenBrowser(address string) { _ = exec.Command(Opener, address).Start() }
