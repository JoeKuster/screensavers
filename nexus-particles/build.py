"""Compile Nexus Particles on Windows from the checked-in source, offline."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import shutil
import subprocess

ROOT = Path(__file__).resolve().parent
APP = 'Nexus Particles.scr'
MANAGED = ('Microsoft.Web.WebView2.Core.dll', 'Microsoft.Web.WebView2.WinForms.dll')
LOADER = 'WebView2Loader.dll'


def sdk_files(root):
    for lib in (root / 'lib/net462', root / 'lib/net45', root):
        paths = [lib / name for name in MANAGED]
        if all(path.is_file() for path in paths):
            break
    else:
        raise ValueError('Missing the WebView2 .NET Framework Core and WinForms assemblies')
    loader = root / 'runtimes/win-x64/native' / LOADER
    if not loader.is_file():
        loader = root / LOADER
    if not loader.is_file():
        raise ValueError('Missing the WebView2 x64 native loader')
    data = loader.read_bytes()
    pe_offset = int.from_bytes(data[60:64], 'little')
    if data[:2] != b'MZ' or data[pe_offset:pe_offset + 6] != b'PE\x00\x00\x64\x86':
        raise ValueError('WebView2Loader.dll must be an x64 Windows executable image')
    return [*paths, loader]


def stage_sdk(root, output):
    files = sdk_files(root)
    output.mkdir(parents=True, exist_ok=True)
    for path in files:
        with (output / path.name).open('xb') as dest, path.open('rb') as source:
            shutil.copyfileobj(source, dest)
    return [output / path.name for path in files]


def build(sdk, output):
    # Build into a fresh directory so the compiler cannot replace a prior artifact.
    output.mkdir(parents=True, exist_ok=False)
    libraries = stage_sdk(sdk, output)
    compiler = Path(os.environ['WINDIR']) / 'Microsoft.NET/Framework64/v4.0.30319/csc.exe'
    cmd = [str(compiler), '/nologo', '/target:winexe', '/optimize+', '/platform:x64',
           '/out:' + str(output / APP), '/resource:' + str(ROOT / 'src/scene.html') + ',Nexus.Scene',
           '/reference:System.Windows.Forms.dll', '/reference:System.Drawing.dll',
           *('/reference:' + str(lib) for lib in libraries[:2]), str(ROOT / 'src/NexusSaver.cs')]
    subprocess.run(cmd, check=True)
    files = [output / APP, *libraries]
    print(json.dumps({p.name: hashlib.sha256(p.read_bytes()).hexdigest() for p in files}, indent=2))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--sdk', required=True, type=Path, help='Trusted, unpacked WebView2 SDK directory')
    parser.add_argument('--out', required=True, type=Path)
    parser.add_argument('--dependencies-only', action='store_true', help='Copy only the three libraries next to a downloaded .scr')
    args = parser.parse_args()
    sdk, output = args.sdk.resolve(), args.out.resolve()
    if os.name != 'nt':
        parser.error('Windows is required')
    if args.dependencies_only:
        for destination in stage_sdk(sdk, output):
            print(destination.name)
    else:
        build(sdk, output)


if __name__ == '__main__':
    main()
