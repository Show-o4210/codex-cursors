"""Build the offline Windows distribution with a fixed manifest and upstream credit."""
from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED
import argparse
import hashlib
import re
import uuid

root = Path(__file__).resolve().parent
built = root / 'Soft' / 'PulseSoft.exe'
files = ('README.md', 'scheme.py', 'check.py', 'inspect_cursor.py', 'verify.py')
roles = ('arrow', 'help', 'appstarting', 'wait', 'crosshair', 'ibeam', 'nwpen',
         'no', 'sizens', 'sizewe', 'sizenwse', 'sizenesw', 'sizeall', 'uparrow',
         'hand', 'pin', 'person')

def assets():
    for name in roles:
        spinner = name in ('appstarting', 'wait')
        yield 'Native/' + name + ('.ani' if spinner or name == 'arrow' else '.cur')
        yield 'Soft/Core/' + name + ('.ani' if spinner else '.cur')
        if not spinner:
            yield 'Soft/Frames/' + name + '.frames'

def normalized(binary):
    # Framework csc varies the PE timestamp and the module ID (also embedded
    # in the generated private implementation class) across identical builds.
    image = bytearray(binary)
    pe = int.from_bytes(image[60:64], 'little')
    if image[pe:pe+4] != b'PE\0\0':
        raise ValueError('Not a PE image')
    image[pe+8:pe+12] = bytes(4)
    match = re.search(rb'<PrivateImplementationDetails>\{([0-9A-Fa-f-]{36})\}', image)
    if match:
        module = uuid.UUID(match[1].decode('ascii'))
        image = image.replace(match[1], bytes(36)).replace(module.bytes_le, bytes(16))
    return image

def package(tested):
    binary = built.read_bytes()
    if tested:
        original = tested.read_bytes()
        if normalized(original) != normalized(binary):
            raise ValueError('Tested executable does not match the local source build')
        binary = original
    out = root.parent / 'dist' / 'Codex-Pulse-High-Refresh-Windows-x64.zip'
    out.parent.mkdir(exist_ok=True)
    license_path = root.parents[1] / 'LICENSE'
    if 'Copyright (c) 2026 silencen0va' not in license_path.read_text(encoding='utf8'):
        raise ValueError('Review upstream license before packaging')
    payload = (*files, *assets())
    for name in payload:
        if not (root / name).is_file():
            raise FileNotFoundError(name)
    with ZipFile(out, 'w', compression=ZIP_DEFLATED, compresslevel=9) as archive:
        archive.write(license_path, 'LICENSE.txt')
        for name in payload:
            archive.write(root / name, name)
        archive.writestr('Soft/PulseSoft.exe', binary)
    print(out)
    print('PulseSoft.exe SHA256', hashlib.sha256(binary).hexdigest())

if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('--tested-exe', type=Path, help='Keep a previously tested copy of the same build')
    package(parser.parse_args().tested_exe)
