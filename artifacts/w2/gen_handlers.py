import importlib
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
ROOT = sys.argv[1]
HEADER = "// <copyright file=\"{0}\" company=\"Fattura Facile\">\n// Copyright (c) Fattura Facile. All rights reserved.\n// </copyright>\n\n"


def words(name):
    return re.sub(r"(?<!^)(?=[A-Z])", " ", name).lower()


def param_name(p):
    return p.rsplit(" ", 1)[1]


def write(path, text):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with open(path, "w", encoding="utf-8", newline="\n") as fh:
        fh.write(text)


def sort_usings(us):
    us = sorted(set(us))
    sysu = [u for u in us if u.startswith("System")]
    rest = [u for u in us if not u.startswith("System")]
    return "".join("using " + u + ";\n" for u in sysu + rest)


def indent(text, n=8):
    pad = " " * n
    return "\n".join((pad + line if line.strip() else line) for line in text.strip("\n").split("\n"))


def emit(spec):
    name = spec["name"]
    ns = spec["ns"]
    kind = spec["kind"]  # query | command | cmd-existing | query-existing
    result = spec["result"]
    req_suffix = "Query" if kind.startswith("query") else "Command"
    req = name + req_suffix
    base_ns = "FatturaFacile.Application.Buying." + ns
    out_dir = os.path.join(ROOT, "FatturaFacile.Application", "Buying", ns)
    if kind in ("query", "command"):
        iface = ("IQuery<" if kind == "query" else "ICommand<") + result + ">"
        if kind == "command":
            iface += ", ITransactionalRequest"
        params = spec.get("params", [])
        text = HEADER.format(req + ".cs")
        us = ["FatturaFacile.Application.Messaging"] + spec.get("req_usings", [])
        text += sort_usings(us) + "\nnamespace " + base_ns + ";\n\n"
        text += "/// <summary>\n/// " + spec["doc"] + "\n/// </summary>\n"
        for p in params:
            text += "/// <param name=\"" + param_name(p) + "\">The " + words(param_name(p)) + ".</param>\n"
        if params:
            text += "public sealed record " + req + "(" + ", ".join(params) + ") : " + iface + ";\n"
        else:
            text += "public sealed record " + req + " : " + iface + ";\n"
        write(os.path.join(out_dir, req + ".cs"), text)
    if "rules" in spec:
        vname = req + "Validator"
        v = HEADER.format(vname + ".cs")
        v += sort_usings(["FluentValidation"] + spec.get("vusings", [])) + "\nnamespace " + base_ns + ";\n\n"
        v += "/// <summary>\n/// Validates <see cref=\"" + req + "\"/>.\n/// </summary>\n"
        v += "public sealed class " + vname + " : AbstractValidator<" + req + ">\n{\n"
        v += "    /// <summary>\n    /// Initializes a new instance of the <see cref=\"" + vname + "\"/> class.\n    /// </summary>\n"
        v += "    public " + vname + "()\n    {\n" + indent(spec["rules"]) + "\n    }\n}\n"
        write(os.path.join(out_dir, vname + ".cs"), v)
    if "deps" not in spec:
        return
    deps = spec["deps"]
    hname = req + "Handler"
    text = HEADER.format(hname + ".cs")
    us = ["MediatR"] + spec.get("usings", [])
    text += sort_usings(us) + "\nnamespace " + base_ns + ";\n\n"
    text += "/// <summary>\n/// Handles <see cref=\"" + req + "\"/>" + (": " + spec["hdoc"] if "hdoc" in spec else "") + ".\n/// </summary>\n"
    for (t, n) in deps:
        text += "/// <param name=\"" + n + "\">The " + words(n[0].upper() + n[1:]) + ".</param>\n"
    ctor = ",\n    ".join(t + " " + n for (t, n) in deps)
    text += "public sealed class " + hname + "(\n    " + ctor + ")\n    : IRequestHandler<" + req + ", " + result + ">\n{\n"
    for const in spec.get("consts", []):
        text += const + "\n\n"
    no_request = kind in ("query", "command") and not spec.get("params")
    for field in spec.get("fields", []):
        text += field + "\n\n"
    text += "    /// <inheritdoc/>\n    public Task<" + result + "> Handle(" + req + " request, CancellationToken cancellationToken)\n    {\n"
    text += "        ArgumentNullException.ThrowIfNull(request);\n        return HandleCoreAsync(" + ("" if no_request else "request, ") + "cancellationToken);\n    }\n"
    for m in spec.get("members", []):
        text += "\n" + m + "\n"
    body = spec["body"].strip("\n")
    sig = "Task<" + result + "> HandleCoreAsync(" + ("" if no_request else req + " request, ") + "CancellationToken cancellationToken)"
    if body.count("await ") == 1 and "return await " in body and body.count("return ") == 1:
        plain = body.replace("return await ", "return ", 1).replace(".ConfigureAwait(false);", ";")
        if "\n" not in plain and plain.startswith("return "):
            text += "\n    private " + sig + "\n        => " + plain[len("return "):] + "\n}\n"
        else:
            text += "\n    private " + sig + "\n    {\n" + indent(plain) + "\n    }\n}\n"
    else:
        text += "\n    private async " + sig + "\n    {\n"
        text += indent(spec["body"]) + "\n    }\n}\n"
    write(os.path.join(out_dir, hname + ".cs"), text)


def emit_class(c):
    name = c["name"]
    ns = c["ns"]
    text = HEADER.format(name + ".cs")
    us = c.get("usings", [])
    text += sort_usings(us) + ("\n" if us else "") + "namespace FatturaFacile.Application.Buying" + ("." + ns if ns else "") + ";\n\n"
    text += "/// <summary>\n/// " + c["doc"] + "\n/// </summary>\n"
    deps = c.get("deps", [])
    for (t, n) in deps:
        text += "/// <param name=\"" + n + "\">The " + words(n[0].upper() + n[1:]) + ".</param>\n"
    if c.get("record"):
        text += c["record"]
    else:
        kind = "static class" if c.get("static") else "sealed class"
        head = "public " + kind + " " + name
        if deps:
            head += "(\n    " + ",\n    ".join(t + " " + n for (t, n) in deps) + ")"
        text += head + (" : " + c["base"] if c.get("base") else "") + "\n{\n" + c["body"].strip("\n") + "\n}\n"
    write(os.path.join(ROOT, "FatturaFacile.Application", "Buying", ns, name + ".cs"), text)


count = 0
for modname in sys.argv[2:]:
    mod = importlib.import_module(modname)
    for spec in getattr(mod, "SPECS", []):
        emit(spec)
        count += 1
    for c in getattr(mod, "CLASSES", []):
        emit_class(c)
        count += 1
print("handlers", count)
