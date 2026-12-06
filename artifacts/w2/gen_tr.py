import json

OUT = "C:/Users/david/source/repos/FatturaFacile.Api.w2/FatturaFacile.Infrastructure/Persistence/Seeding/Data/translations/buying-master-data.json"

keys = ["supplier", "catalog", "price", "contract", "contract_line", "call_off", "document", "evaluation", "scorecard", "settings", "approval_matrix", "report"]

en = ["supplier", "supplier catalogue entry", "supplier price break", "supplier contract", "supplier contract line", "contract call-off", "supplier document", "supplier evaluation", "supplier scorecard", "procurement settings", "approval matrix", "procurement report"]
it = ["fornitore", "voce di catalogo fornitore", "scaglione di prezzo fornitore", "contratto fornitore", "riga di contratto fornitore", "richiamo di contratto", "documento fornitore", "valutazione fornitore", "scheda fornitore", "impostazioni acquisti", "matrice di approvazione", "report acquisti"]
de = ["Lieferant", "Lieferantenkatalogeintrag", "Lieferantenpreisstaffel", "Lieferantenvertrag", "Lieferantenvertragsposition", "Vertragsabruf", "Lieferantendokument", "Lieferantenbewertung", "Lieferanten-Scorecard", "Einkaufseinstellungen", "Genehmigungsmatrix", "Einkaufsbericht"]
fr = ["fournisseur", "entree de catalogue fournisseur", "palier de prix fournisseur", "contrat fournisseur", "ligne de contrat fournisseur", "appel de contrat", "document fournisseur", "evaluation fournisseur", "fiche fournisseur", "parametres d'achat", "matrice d'approbation", "rapport d'achats"]

msgs = {
    "en": ("Matrix deactivated", "Approval submitted"),
    "it-IT": ("Matrice disattivata", "Approvazione inviata"),
    "it-CH": ("Matrice disattivata", "Approvazione inviata"),
    "de-CH": ("Matrix deaktiviert", "Genehmigung eingereicht"),
    "fr-CH": ("Matrice desactivee", "Approbation soumise"),
}
labels = {"en": en, "it-IT": it, "it-CH": it, "de-CH": de, "fr-CH": fr}

out = {}
for loc in ["it-CH", "de-CH", "fr-CH", "en", "it-IT"]:
    d = {}
    for k, v in zip(keys, labels[loc]):
        d["api.labels.buying_" + k] = v
    d["buying.messages.matrix_deactivated"] = msgs[loc][0]
    d["buying.messages.approval_submitted"] = msgs[loc][1]
    out[loc] = d
open(OUT, "w", encoding="utf-8", newline="\n").write(json.dumps(out, indent=2, ensure_ascii=False) + "\n")
print("ok")
