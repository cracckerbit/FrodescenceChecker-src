from pathlib import Path
import hashlib, json
root = Path(__file__).resolve().parents[1]
for row in json.loads((root / 'analysis/resources.json').read_text()):
    p = root / 'resources' / row['name']
    assert p.stat().st_size == row['size'], p
    assert hashlib.sha256(p.read_bytes()).hexdigest() == row['sha256'], p
print('All four original resources match SHA256.')
