package main

import (
	"os"
	"path/filepath"
)

// A portable installation may keep both FFmpeg tools under tools beside v2.exe.
// Never search the video project itself or change the user's persistent PATH.
func init() {
	exe, err := os.Executable()
	if err != nil {
		return
	}
	dir := filepath.Join(filepath.Dir(exe), "tools")
	for _, name := range []string{"ffmpeg.exe", "ffprobe.exe"} {
		if fi, err := os.Stat(filepath.Join(dir, name)); err != nil || !fi.Mode().IsRegular() {
			return
		}
	}
	_ = os.Setenv("PATH", os.Getenv("PATH")+string(os.PathListSeparator)+dir)
}
