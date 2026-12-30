"""Publishes the failed tests of the TRX reports as GitHub annotations, which are readable without signing in.

Failures with the same error at the same place are grouped, so that one root cause takes one entry however many tests
it breaks while each assertion that fails keeps its own.
Usage: annotate-test-failures.py <results directory>
"""
import glob
import os
import re
import sys
import xml.etree.ElementTree as ElementTree

NAMESPACE = {"t": "http://microsoft.com/schemas/VisualStudio/TeamTest/2010"}
# GitHub keeps 10 annotations per step and level and cuts long messages
CHUNK_SIZE = 3500
MAX_CHUNKS = 10


def describe(result):
    error = result.find("t:Output/t:ErrorInfo", NAMESPACE)
    message = error.findtext("t:Message", "", NAMESPACE) if error is not None else ""
    trace = error.findtext("t:StackTrace", "", NAMESPACE) if error is not None else ""
    lines = [line.strip() for line in message.splitlines() if line.strip()][:4]
    frame = next((line.strip() for line in trace.splitlines() if "FatturaFacile." in line), "")
    # "at Some.Long.Method(args) in /_/path/File.cs:line 12": the file and line say it all
    location = re.search(r" in .*?/(?:src|tests)/[^/]+/(.+)$", frame)
    return " | ".join(lines)[:300], (location.group(1) if location else frame)[:200]


def main(directory):
    groups = {}
    failed = 0
    for path in glob.glob(os.path.join(directory, "**", "*.trx"), recursive=True):
        root = ElementTree.parse(path).getroot()
        for result in root.iterfind("t:Results/t:UnitTestResult", NAMESPACE):
            if result.get("outcome") != "Failed":
                continue
            failed += 1
            message, frame = describe(result)
            # Identifiers and numbers differ between tests that fail for the same reason
            key = (re.sub(r"[0-9a-fA-F]{8}-[0-9a-fA-F-]{27}|\d+", "#", message), frame)
            groups.setdefault(key, (message, frame, []))[2].append(result.get("testName", "?"))
        for info in root.iterfind("t:ResultSummary/t:RunInfos/t:RunInfo", NAMESPACE):
            text = info.findtext("t:Text", "", NAMESPACE).strip()
            if info.get("outcome") == "Error" and text:
                groups.setdefault(text[:500], (text[:500], "", []))

    if not groups:
        return

    chunks = [""]
    for message, frame, tests in sorted(groups.values(), key=lambda group: -len(group[2])):
        names = ", ".join(re.sub(r"^FatturaFacile\.\w+Tests\.|\(.*", "", test) for test in tests[:2])
        entry = f"[{len(tests)}] {message} @ {frame} :: {names}\n"
        if chunks[-1] and len(chunks[-1]) + len(entry) > CHUNK_SIZE:
            chunks.append("")
        chunks[-1] += entry

    level = "error" if os.environ.get("TESTS_BLOCKING") == "true" else "warning"
    for index, chunk in enumerate(chunks[:MAX_CHUNKS], start=1):
        escaped = chunk.replace("%", "%25").replace("\r", "%0D").replace("\n", "%0A")
        print(f"::{level} title=Failed tests {index}/{len(chunks)} ({failed} failures)::{escaped}")


if __name__ == "__main__":
    main(sys.argv[1])
