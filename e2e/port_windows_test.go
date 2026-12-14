package e2e

import (
	"os"
	"path/filepath"
	"strings"
	"testing"
)

func TestWindowsVideoHistory(t *testing.T) {
	dir := filepath.Join(t.TempDir(), "视频 项目")
	must(t, os.Mkdir(dir, 0755))
	newProject(t, dir)
	clip := filepath.Join(t.TempDir(), "镜头 01.mp4")
	orig := writeRandom(t, clip, 4096)
	mustRun(t, dir, nil, "import", clip)
	key := "assets/imported/镜头 01.mp4"
	checkImported(t, dir, key, orig)
	save(t, dir, "-m", "初剪", "--change", "片头", "--render", filepath.FromSlash(key))
	dest := filepath.Join(dir, key)
	st, err := os.Stat(dest)
	must(t, err)
	changed := writeRandom(t, dest, len(orig))
	must(t, os.Chtimes(dest, st.ModTime(), st.ModTime()))
	save(t, dir, "-m", "精剪", "--change", "替换片头", "--render", filepath.FromSlash(key))
	if assets(t, dir)[key].Sha256 != sum(changed) {
		t.Fatal("missed edit with preserved mtime")
	}
	url := serveDiff(t, dir)
	if got := get(t, url+"video/v1", "", 200); got != string(orig) {
		t.Fatal("snapshot changed with working file")
	}
	restore(t, dir, "v1")
	if read(t, dest) != string(orig) {
		t.Fatal("restore did not reproduce original")
	}
}

func TestWindowsManualUpdate(t *testing.T) {
	out, code := v2(t, t.TempDir(), nil, "update")
	if code != 1 || !strings.Contains(out, "community Windows build") {
		t.Fatalf("update: %d %s", code, out)
	}
}
