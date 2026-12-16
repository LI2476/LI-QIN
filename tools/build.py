#!/usr/bin/env python3
"""Build LI清 with the C# compiler that ships with .NET Framework 4.x."""
import os
import shutil
import subprocess
import sys
import zipfile
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
CSC = Path(r"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe")
RELEASE_DIR = ROOT / "dist" / "LI清"
EXE_NAME = "LI清.exe"


def compile_app(out_exe: Path) -> None:
    sources = sorted(str(p) for p in (ROOT / "src").glob("*.cs"))
    out_exe.parent.mkdir(parents=True, exist_ok=True)
    cmd = [
        str(CSC), "/nologo", "/target:winexe", "/platform:anycpu", "/optimize+",
        "/codepage:65001", "/r:System.dll", "/r:System.Core.dll",
        "/r:System.Drawing.dll", "/r:System.Windows.Forms.dll",
        "/win32icon:" + str(ROOT / "assets" / "app.ico"),
        "/win32manifest:" + str(ROOT / "src" / "app.manifest"),
        "/out:" + str(out_exe),
    ] + sources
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
        for name in ("AppConfig.cs", "Loc.cs", "ProcessPolicy.cs", "Cleaner.cs", "Native.cs")
    ]
    cmd = [
        str(CSC), "/nologo", "/target:exe", "/optimize+", "/codepage:65001", "/nowarn:0649",
        "/r:System.dll", "/r:System.Core.dll",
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


def main() -> None:
    if not CSC.exists():
        raise SystemExit("找不到 .NET Framework 4.x 编译器: " + str(CSC))
    if "--test" in sys.argv:
        raise SystemExit(run_tests())
    skip_package = "--no-package" in sys.argv
    out_exe = (RELEASE_DIR / EXE_NAME) if not skip_package else (ROOT / "dist" / EXE_NAME)
    compile_app(out_exe)
    if skip_package:
        print("Built:", out_exe)
        return

    readme = ROOT / "使用说明.txt"
    if readme.exists():
        shutil.copy2(readme, RELEASE_DIR / "使用说明.txt")
    report = ROOT / "交付报告_中英.md"
    if report.exists():
        shutil.copy2(report, RELEASE_DIR / "交付报告_中英.md")
    zip_path = ROOT / "dist" / "LI清_v1.4.2.zip"
    if zip_path.exists():
        zip_path.unlink()
    with zipfile.ZipFile(zip_path, "w", zipfile.ZIP_DEFLATED) as zf:
        for name in [EXE_NAME, "使用说明.txt", "交付报告_中英.md"]:
            p = RELEASE_DIR / name
            if p.exists():
                zf.write(p, "LI清/" + name)
    print("Built:", RELEASE_DIR / EXE_NAME)
    print("Package:", zip_path)


if __name__ == "__main__":
    main()
