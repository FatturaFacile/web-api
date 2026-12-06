import os
import shutil
import sys

# Usage: python3 -I copynew.py <fork-name>; copies files that exist only in the fork into the main tree.
main = r"C:/Users/david/source/repos/FatturaFacile.Api"
fork = r"C:/Users/david/source/repos/forks/" + sys.argv[1]
skip = {"bin", "obj", ".git", ".vs", "TestResults"}
copied = 0
changed = []
for base, dirs, files in os.walk(fork):
    dirs[:] = [d for d in dirs if d not in skip]
    for name in files:
        src = os.path.join(base, name)
        rel = os.path.relpath(src, fork)
        dst = os.path.join(main, rel)
        if not os.path.exists(dst):
            os.makedirs(os.path.dirname(dst), exist_ok=True)
            shutil.copy2(src, dst)
            copied += 1
        else:
            with open(src, "rb") as a, open(dst, "rb") as b:
                if a.read() != b.read():
                    changed.append(rel)
print("copied", copied)
for rel in changed:
    print("DIFF", rel)
