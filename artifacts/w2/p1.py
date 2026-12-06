p = "gen_domain.py"
s = open(p, encoding="utf-8").read()
s = s.replace('line += ".HasPrecision(" + o["prec"] + ")"', 'line += ".HasPrecision(" + o["prec"].replace(",", ", ") + ")"')
open(p, "w", encoding="utf-8", newline="\n").write(s)
