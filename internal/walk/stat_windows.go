package walk

import (
	"encoding/binary"
	"os"

	"golang.org/x/sys/windows"
)

// The creation time is not the change time. Read FILE_BASIC_INFO.ChangeTime
// alongside the file ID, so preserving last-write time cannot hide an edit.
func statKey(p string) (key, error) {
	f, err := os.Open(p)
	if err != nil {
		return key{}, err
	}
	defer func() { _ = f.Close() }()
	h := windows.Handle(f.Fd())
	var info windows.ByHandleFileInformation
	if err := windows.GetFileInformationByHandle(h, &info); err != nil {
		return key{}, err
	}
	k := key{Size: int64(info.FileSizeHigh)<<32 | int64(info.FileSizeLow), Mtime: info.LastWriteTime.Nanoseconds(), Inode: uint64(info.FileIndexHigh)<<32 | uint64(info.FileIndexLow)}
	var basic [40]byte
	if windows.GetFileInformationByHandleEx(h, windows.FileBasicInfo, &basic[0], uint32(len(basic))) == nil {
		k.Ctime = int64(binary.LittleEndian.Uint64(basic[24:32]))
	}
	return k, nil
}

// Some removable and network disks do not expose a usable change time.
func cacheable(k key) bool { return k.Ctime != 0 && k.Inode != 0 }
