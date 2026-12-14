package e2e

import (
	"os"
	"syscall"
	"testing"
)

func lastRead(t *testing.T, path string) int64 {
	t.Helper()
	info, err := os.Stat(path)
	must(t, err)
	return info.Sys().(*syscall.Win32FileAttributeData).LastAccessTime.Nanoseconds()
}
