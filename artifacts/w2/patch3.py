import os

D = os.path.dirname(os.path.abspath(__file__))
p = os.path.join(D, "gen_handlers.py")
s = open(p, encoding="utf-8").read()
a = s.index('    text += "\\n    private async Task<" + result + "> HandleCoreAsync(')
b = s.index("    write(os.path.join(out_dir, hname", a)
new = '''    body = spec["body"].strip("\\n")
    sig = "Task<" + result + "> HandleCoreAsync(" + ("" if no_request else req + " request, ") + "CancellationToken cancellationToken)"
    if body.count("await ") == 1 and body.startswith("return await ") and body.count("return ") == 1:
        plain = body.replace("return await ", "return ", 1).replace(".ConfigureAwait(false);", ";")
        if "\\n" not in plain:
            text += "\\n    private " + sig + "\\n        => " + plain[len("return "):] + "\\n}\\n"
        else:
            text += "\\n    private " + sig + "\\n    {\\n" + indent(plain) + "\\n    }\\n}\\n"
    else:
        text += "\\n    private async " + sig + "\\n    {\\n"
        text += indent(spec["body"]) + "\\n    }\\n}\\n"
'''
s = s[:a] + new + s[b:]
open(p, "w", encoding="utf-8", newline="\n").write(s)


def rep(name, old, nw):
    q = os.path.join(D, name)
    t = open(q, encoding="utf-8").read()
    if old not in t:
        raise SystemExit("missing in " + name + ": " + old[:80])
    open(q, "w", encoding="utf-8", newline="\n").write(t.replace(old, nw, 1))


rep("h_srm.py", "return await analytics.OpenOrdersAsync(await calendar.TodayAsync(cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);",
    "var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);\nreturn await analytics.OpenOrdersAsync(today, cancellationToken).ConfigureAwait(false);")
rep("h_qualification.py", "return new ExpiredQualificationsDto(await qualification.ExpireQualificationsAsync(cancellationToken).ConfigureAwait(false));",
    "var expired = await qualification.ExpireQualificationsAsync(cancellationToken).ConfigureAwait(false);\nreturn new ExpiredQualificationsDto(expired);")
print("ok")
