import os
import sys

sys.path.insert(0, os.path.dirname(__file__))
from spec import ENTITIES

ROOT = sys.argv[1]
HEADER = "// <copyright file=\"{0}\" company=\"Fattura Facile\">\n// Copyright (c) Fattura Facile. All rights reserved.\n// </copyright>\n\n"


def write(path, text):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with open(path, "w", encoding="utf-8", newline="\n") as fh:
        fh.write(text)


def prop_default(cs, opts):
    if "default" in opts:
        return " = " + opts["default"] + ";"
    if cs == "string":
        return " = string.Empty;"
    return ""


for e in ENTITIES:
    name = e["name"]
    ifaces = "BaseEnterpriseEntity, ITenantEntity" + (", ICompanyEntity" if e["company"] else "")
    out = HEADER.format(name + ".cs")
    out += "using FatturaFacile.Domain.Primitives;\n\nnamespace FatturaFacile.Domain.Buying;\n\n"
    out += "/// <summary>\n/// " + e["doc"] + "\n/// </summary>\n"
    out += "public sealed class " + name + " : " + ifaces + "\n{\n"
    if e.get("identity"):
        out += "    /// <summary>\n    /// Initializes a new instance of the <see cref=\"" + name + "\"/> class with the identifier of the record it extends.\n    /// </summary>\n"
        out += "    /// <param name=\"id\">The identifier.</param>\n"
        out += "    public " + name + "(Guid id)\n    {\n        AssignIdentity(id);\n    }\n\n"
    out += "    /// <inheritdoc/>\n    public Guid? TenantId { get; private set; }\n\n"
    if e["company"]:
        out += "    /// <inheritdoc/>\n    public Guid? CompanyId { get; private set; }\n\n"
    for (fname, cs, snake, doc, o) in e["fields"]:
        if cs == "bool":
            summary = "Gets or sets a value indicating whether " + doc.replace("whether ", "", 1) if doc.startswith("whether") else "Gets or sets " + doc
        else:
            summary = "Gets or sets " + doc
        out += "    /// <summary>\n    /// " + summary + ".\n    /// </summary>\n"
        out += "    public " + cs + " " + fname + " { get; set; }" + prop_default(cs, o).replace(" = ", " = ", 1) + "\n\n"
    out += "    /// <inheritdoc/>\n    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;\n"
    if e["company"]:
        out += "\n    /// <inheritdoc/>\n    public void AssignCompany(Guid? companyId) => CompanyId = companyId;\n"
    out += "}\n"
    # an auto property with initializer must keep the "{ get; set; } = x;" form
    out = out.replace(" { get; set; } = ", " { get; set; } = ")
    write(os.path.join(ROOT, "FatturaFacile.Domain", "Buying", name + ".cs"), out)

    # configuration
    cfg = HEADER.format(name + "Configuration.cs")
    cfg += "using FatturaFacile.Domain.Buying;\nusing FatturaFacile.Domain.Platform;\nusing Microsoft.EntityFrameworkCore;\nusing Microsoft.EntityFrameworkCore.Metadata.Builders;\n\n"
    cfg += "namespace FatturaFacile.Infrastructure.Persistence.Configurations;\n\n"
    cfg += "/// <summary>\n/// Maps <see cref=\"" + name + "\"/> to \"" + e["table"] + "\".\n/// </summary>\n"
    cfg += "public sealed class " + name + "Configuration : IEntityTypeConfiguration<" + name + ">\n{\n"
    cfg += "    /// <inheritdoc/>\n    public void Configure(EntityTypeBuilder<" + name + "> builder)\n    {\n"
    cfg += "        ArgumentNullException.ThrowIfNull(builder);\n"
    cfg += "        _ = builder.ToTable(\"" + e["table"] + "\");\n        EnterpriseEntityMapping.MapEnterpriseColumns(builder);\n\n"
    cfg += "        _ = builder.Property(e => e.TenantId);\n"
    if e["company"]:
        cfg += "        _ = builder.Property(e => e.CompanyId);\n"
    for (fname, cs, snake, doc, o) in e["fields"]:
        line = "        _ = builder.Property(e => e." + fname + ")"
        if "max" in o:
            line += ".HasMaxLength(" + str(o["max"]) + ")"
        if "prec" in o:
            line += ".HasPrecision(" + o["prec"].replace(",", ", ") + ")"
        if cs == "string" and not o.get("text", False):
            line += ".IsRequired()"
        elif cs == "string" and o.get("text", False):
            line += ".IsRequired()"
        cfg += line + ";\n"
    cfg += "\n        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);\n"
    if e["company"]:
        cfg += "        _ = builder.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.SetNull);\n"
    for (prop, target, behavior) in e["fks"]:
        cfg += "        _ = builder.HasOne<" + target + ">().WithMany().HasForeignKey(e => e." + prop + ").OnDelete(DeleteBehavior." + behavior + ");\n"
    for idx in e["indexes"]:
        if len(idx) == 1:
            cfg += "        _ = builder.HasIndex(e => e." + idx[0] + ");\n"
        else:
            cfg += "        _ = builder.HasIndex(e => new { " + ", ".join("e." + p for p in idx) + " });\n"
    cfg += "    }\n}\n"
    write(os.path.join(ROOT, "FatturaFacile.Infrastructure", "Persistence", "Configurations", name + "Configuration.cs"), cfg)

# DbSet snippet
snippet = ""
for e in ENTITIES:
    n = e["name"]
    plural = n + "s" if not n.endswith("y") else n[:-1] + "ies"
    snippet += "    /// <summary>\n    /// Gets the " + n + " set.\n    /// </summary>\n    public DbSet<" + n + "> " + plural + " => Set<" + n + ">();\n\n"
write(os.path.join(os.path.dirname(__file__), "dbsets.txt"), snippet)
print("ok", len(ENTITIES))
