package store

const copyReason = ""

// Clone makes an independent snapshot. Hard links would let edits change saved versions.
func Clone(src, dst string) error { return copyFile(src, dst) }
