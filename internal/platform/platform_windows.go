package platform

import (
	"net/url"
	"os"

	"golang.org/x/sys/windows"
)

// This community build has no upstream update artifact.
const ReleaseFile = ""

func InstallHint(pkg string) string {
	id := map[string]string{"git": "Git.Git", "ffmpeg": "Gyan.FFmpeg"}[pkg]
	return "Install " + pkg + " with `winget install -e --id " + id + "`"
}

// Set only by the end-to-end test build, which has no shell opener to stub.
var testingBrowser string

// OpenBrowser sends only web URLs to the default handler, without a shell.
func OpenBrowser(address string) {
	u, err := url.Parse(address)
	if err != nil || u.Host == "" || (u.Scheme != "https" && u.Scheme != "http") {
		return
	}
	if testingBrowser == "yes" {
		if p := os.Getenv("V2_TEST_BROWSER"); p != "" {
			_ = os.WriteFile(p, []byte(address+"\n"), 0600)
		}
		return
	}
	ptr, err := windows.UTF16PtrFromString(address)
	if err == nil {
		_ = windows.ShellExecute(0, nil, ptr, nil, nil, windows.SW_SHOWNORMAL)
	}
}
