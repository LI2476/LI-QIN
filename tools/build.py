#!/usr/bin/env python3
"""Build the LI清 Open-source Edition (fully offline, single exe).

This tree is self-contained: sources, assets, docs, tests and tools all live
under this folder. Output goes to the shared ../dist directory.
"""
import os
import shutil
import subprocess
import sys
import zipfile
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
DIST = ROOT.parent / "dist"
CSC = Path(r"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe")
EXE_NAME = "LI清.exe"
VERSION = "2.4.0"
LABEL = "开源版"


def sources():
    return sorted(str(p) for p in (ROOT / "src").glob("*.cs"))


def compile_to(out_exe: Path, target: str = "winexe", quiet: bool = False) -> None:
    """Open-source edition: plain compile, no EDITION_FULL symbol, no LIProtect."""
    out_exe.parent.mkdir(parents=True, exist_ok=True)
    cmd = [
        str(CSC), "/nologo", "/target:" + target, "/platform:anycpu", "/optimize+",
        "/codepage:65001", "/r:System.dll", "/r:System.Core.dll",
        "/r:System.Drawing.dll", "/r:System.Windows.Forms.dll",
        "/win32icon:" + str(ROOT / "assets" / "app.ico"),
        "/win32manifest:" + str(ROOT / "src" / "app.manifest"),
        "/out:" + str(out_exe),
    ] + sources()
    if not quiet:
        print("Compiling", out_exe)
    proc = subprocess.run(cmd, capture_output=True, text=True, encoding="utf-8", errors="replace")
    if proc.stdout.strip():
        print(proc.stdout.strip())
    if proc.stderr.strip():
        print(proc.stderr.strip(), file=sys.stderr)
    if proc.returncode != 0:
        raise SystemExit(proc.returncode)


def run_tests() -> int:
    out_exe = ROOT / "tests" / "RunTests.exe"
    engine_sources = [
        ROOT / "src" / name
        for name in ("AppConfig.cs", "Loc.cs", "ProcessPolicy.cs", "Cleaner.cs", "Native.cs",
                     "EditionInfo.cs", "ThemeManager.cs", "UiTheme.cs", "Icons.cs")
    ]
    cmd = [
        str(CSC), "/nologo", "/target:exe", "/optimize+", "/codepage:65001", "/nowarn:0649",
        "/r:System.dll", "/r:System.Core.dll", "/r:System.Drawing.dll", "/r:System.Windows.Forms.dll",
        "/out:" + str(out_exe), str(ROOT / "tests" / "RunTests.cs"),
    ] + [str(p) for p in engine_sources]
    print("Compiling tests")
    proc = subprocess.run(cmd, capture_output=True, text=True, encoding="utf-8", errors="replace")
    if proc.stdout.strip():
        print(proc.stdout.strip())
    if proc.stderr.strip():
        print(proc.stderr.strip(), file=sys.stderr)
    if proc.returncode != 0:
        return proc.returncode
    return subprocess.run([str(out_exe)]).returncode


def package() -> None:
    release_dir = DIST / ("LI清_" + LABEL)
    out_exe = release_dir / EXE_NAME
    release_dir.mkdir(parents=True, exist_ok=True)
    compile_to(out_exe)
    print("Compiled:", out_exe)

    for src_name, dst_name in (("使用说明.txt", "使用说明.txt"),
                               ("交付报告_中英.md", "交付报告_中英.md"),
                               ("版本更新记录.md", "版本更新记录.md")):
        p = ROOT / src_name
        if p.exists():
            shutil.copy2(p, release_dir / dst_name)

    zip_path = DIST / ("LI清_%s_v%s.zip" % (LABEL, VERSION))
    if zip_path.exists():
        zip_path.unlink()
    folder = "LI清_" + LABEL
    with zipfile.ZipFile(zip_path, "w", zipfile.ZIP_DEFLATED) as zf:
        for name in (EXE_NAME, "使用说明.txt", "交付报告_中英.md", "版本更新记录.md"):
            p = release_dir / name
            if p.exists():
                zf.write(p, folder + "/" + name)
    print("Built:", out_exe)
    print("Package:", zip_path)


def main() -> None:
    if not CSC.exists():
        raise SystemExit("找不到 .NET Framework 4.x 编译器: " + str(CSC))
    args = sys.argv[1:]
    if "--test" in args:
        raise SystemExit(run_tests())
    if "--no-package" in args:
        compile_to(DIST / EXE_NAME)
        print("Built:", DIST / EXE_NAME)
        return
    package()


if __name__ == "__main__":
    main()
