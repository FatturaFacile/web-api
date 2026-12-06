import os
import shutil
import sys

source = r"C:/Users/david/source/repos/FatturaFacile.Api"
name = sys.argv[1]
target = r"C:/Users/david/source/repos/forks/" + name

skip_dirs = {"bin", "obj", ".git", ".vs", "docs", "node_modules", "TestResults"}


def ignore(directory, entries):
    return [entry for entry in entries if entry in skip_dirs]


if os.path.exists(target):
    shutil.rmtree(target)
shutil.copytree(source, target, ignore=ignore)
print("created", target)
