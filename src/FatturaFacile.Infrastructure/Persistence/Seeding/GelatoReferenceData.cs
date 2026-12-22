// <copyright file="GelatoReferenceData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArtisanalGelato;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// Reference ingredient definitions ported 1:1 from Laravel's GelatoReferenceSeeder.
/// </summary>
internal static class GelatoReferenceData
{
    /// <summary>Gets all reference ingredient rows.</summary>
    /// <returns>The sequence of reference ingredient rows.</returns>
    public static IEnumerable<GelatoReferenceRow> Rows()
    {
        foreach (var row in DairyAndEggs())
        {
            yield return row;
        }

        foreach (var row in Sweeteners())
        {
            yield return row;
        }

        foreach (var row in Stabilizers())
        {
            yield return row;
        }

        foreach (var row in NutsAndSeeds())
        {
            yield return row;
        }

        foreach (var row in Chocolate())
        {
            yield return row;
        }

        foreach (var row in Flavorings())
        {
            yield return row;
        }

        foreach (var row in Fruits())
        {
            yield return row;
        }
    }

    private static GelatoReferenceRow R(
        string code,
        string names,
        string category,
        decimal[] idx,
        (decimal Sugar, string SoluteClass) sugar,
        decimal[] nutri,
        Extras? extras = null)
    {
        var parts = names.Split('|');
        var ex = extras ?? new Extras();
        IReadOnlyList<string> allergenList = string.IsNullOrEmpty(ex.Allergens) ? [] : ex.Allergens.Split(',');
        return new GelatoReferenceRow
        {
            Code = code,
            It = parts[0],
            En = parts[1],
            De = parts[2],
            Fr = parts[3],
            Category = category,
            Pod = idx[0],
            Pac = idx[1],
            MilkFatPercent = idx[2],
            OtherFatPercent = idx[3],
            SlngPercent = idx[4],
            TotalSolidsPercent = idx[5],
            SugarPercent = sugar.Sugar,
            SoluteClass = sugar.SoluteClass,
            FiberPercent = nutri[0],
            ProteinPercent = nutri[1],
            KcalPer100g = nutri[2],
            CostPerKg = nutri[3],
            Allergens = allergenList,
            IsVegan = !(ex.Flags ?? string.Empty).Contains('n', StringComparison.Ordinal),
            IsDefrosted = (ex.Flags ?? string.Empty).Contains('f', StringComparison.Ordinal),
            Brix = ex.Brix,
            CocoaButterPercent = ex.CocoaButter,
            CocoaMassPercent = ex.CocoaMass,
        };
    }

    private static IReadOnlyList<GelatoReferenceRow> DairyAndEggs() =>
    [
        R("MILK_WHOLE", "Latte intero|Whole milk|Vollmilch|Lait entier", "DAIRY", [0.8m, 0m, 3.6m, 0m, 8.6m, 12.2m], (4.9m, "none"), [0m, 3.3m, 64m, 1.3m], new Extras(Allergens: "milk", Flags: "n")),
        R("MILK_SKIM", "Latte scremato|Skim milk|Magermilch|Lait écrémé", "DAIRY", [0.8m, 0m, 0.1m, 0m, 9.0m, 9.1m], (4.9m, "none"), [0m, 3.4m, 35m, 1.2m], new Extras(Allergens: "milk", Flags: "n")),
        R("MILK_PARTLY", "Latte parzialmente scremato|Semi-skimmed milk|Teilentrahmte Milch|Lait demi-écrémé", "DAIRY", [0.8m, 0m, 1.6m, 0m, 8.9m, 10.5m], (4.9m, "none"), [0m, 3.4m, 46m, 1.2m], new Extras(Allergens: "milk", Flags: "n")),
        R("MILK_HIGH_FAT", "Latte alta qualità 3,8%|High-quality milk 3.8%|Hochwertige Milch 3,8%|Lait de qualité 3,8%", "DAIRY", [0.8m, 0m, 3.8m, 0m, 8.6m, 12.4m], (4.9m, "none"), [0m, 3.3m, 65m, 1.5m], new Extras(Allergens: "milk", Flags: "n")),
        R("MILK_GOAT", "Latte di capra|Goat milk|Ziegenmilch|Lait de chèvre", "DAIRY", [0.8m, 0m, 3.8m, 0m, 8.4m, 12.2m], (4.9m, "none"), [0m, 3.4m, 69m, 2.6m], new Extras(Allergens: "milk", Flags: "n")),
        R("MILK_SHEEP", "Latte di pecora|Sheep milk|Schafmilch|Lait de brebis", "DAIRY", [0.9m, 0m, 6.5m, 0m, 10.5m, 17.0m], (5.1m, "none"), [0m, 5.5m, 100m, 2.9m], new Extras(Allergens: "milk", Flags: "n")),
        R("MILK_BUFFALO", "Latte di bufala|Buffalo milk|Büffelmilch|Lait de bufflonne", "DAIRY", [0.8m, 0m, 8.0m, 0m, 9.2m, 17.2m], (4.7m, "none"), [0m, 4.5m, 97m, 2.4m], new Extras(Allergens: "milk", Flags: "n")),
        R("CREAM_20", "Panna 20%|Cream 20%|Rahm 20%|Crème 20%", "DAIRY", [0.6m, 0m, 20m, 0m, 7.3m, 27.3m], (3.8m, "none"), [0m, 2.7m, 205m, 2.9m], new Extras(Allergens: "milk", Flags: "n")),
        R("CREAM_35", "Panna fresca 35%|Fresh cream 35%|Frischer Rahm 35%|Crème fraîche 35%", "DAIRY", [0.5m, 0m, 35m, 0m, 5.6m, 40.6m], (3.0m, "none"), [0m, 2.2m, 340m, 4.2m], new Extras(Allergens: "milk", Flags: "n")),
        R("CREAM_38", "Panna fresca 38%|Fresh cream 38%|Frischer Rahm 38%|Crème fraîche 38%", "DAIRY", [0.5m, 0m, 38m, 0m, 5.4m, 43.4m], (2.9m, "none"), [0m, 2.1m, 363m, 4.6m], new Extras(Allergens: "milk", Flags: "n")),
        R("CREAM_UHT_35", "Panna UHT 35%|UHT cream 35%|UHT-Rahm 35%|Crème UHT 35%", "DAIRY", [0.5m, 0m, 35m, 0m, 5.6m, 40.6m], (3.0m, "none"), [0m, 2.2m, 340m, 3.4m], new Extras(Allergens: "milk", Flags: "n")),
        R("SMP", "Latte scremato in polvere|Skim milk powder|Magermilchpulver|Lait écrémé en poudre", "DAIRY", [8m, 0m, 0.8m, 0m, 95m, 96m], (50m, "none"), [0m, 35m, 360m, 6.5m], new Extras(Allergens: "milk", Flags: "n")),
        R("WMP", "Latte intero in polvere|Whole milk powder|Vollmilchpulver|Lait entier en poudre", "DAIRY", [6m, 0m, 26m, 0m, 70m, 97m], (38m, "none"), [0m, 26m, 500m, 7.5m], new Extras(Allergens: "milk", Flags: "n")),
        R("BUTTERMILK_POWDER", "Latticello in polvere|Buttermilk powder|Buttermilchpulver|Babeurre en poudre", "DAIRY", [7m, 0m, 5m, 0m, 86m, 96m], (47m, "none"), [0m, 33m, 390m, 6.8m], new Extras(Allergens: "milk", Flags: "n")),
        R("WHEY_POWDER", "Siero di latte in polvere|Whey powder|Molkenpulver|Lactosérum en poudre", "DAIRY", [10m, 0m, 1m, 0m, 94m, 96m], (70m, "none"), [0m, 12m, 350m, 2.4m], new Extras(Allergens: "milk", Flags: "n")),
        R("BUTTER", "Burro|Butter|Butter|Beurre", "DAIRY", [0m, 0m, 82m, 0m, 1.2m, 84m], (4.9m, "none"), [0m, 0.8m, 740m, 8.5m], new Extras(Allergens: "milk", Flags: "n")),
        R("BUTTER_CLARIFIED", "Burro chiarificato|Clarified butter|Butterreinfett|Beurre clarifié", "DAIRY", [0m, 0m, 99m, 0m, 0.3m, 99.5m], (0m, "none"), [0m, 0.1m, 890m, 11.0m], new Extras(Allergens: "milk", Flags: "n")),
        R("CONDENSED_MILK", "Latte condensato zuccherato|Sweetened condensed milk|Gezuckerte Kondensmilch|Lait concentré sucré", "DAIRY", [49m, 55m, 8.5m, 0m, 20.5m, 73m], (56m, "sucrose"), [0m, 7.5m, 330m, 3.8m], new Extras(Allergens: "milk", Flags: "n")),
        R("EVAPORATED_MILK", "Latte evaporato|Evaporated milk|Kondensmilch|Lait évaporé", "DAIRY", [1.7m, 0m, 7.5m, 0m, 17.5m, 25m], (9.7m, "none"), [0m, 6.8m, 134m, 2.8m], new Extras(Allergens: "milk", Flags: "n")),
        R("YOGURT_WHITE", "Yogurt bianco intero|Plain whole yogurt|Naturjoghurt|Yaourt nature entier", "DAIRY", [0.7m, 0m, 3.4m, 0m, 8.4m, 12.0m], (4.3m, "none"), [0m, 3.8m, 63m, 2.1m], new Extras(Allergens: "milk", Flags: "n")),
        R("YOGURT_GREEK", "Yogurt greco 10%|Greek yogurt 10%|Griechischer Joghurt 10%|Yaourt grec 10%", "DAIRY", [0.5m, 0m, 10m, 0m, 7.5m, 17.5m], (3.6m, "none"), [0m, 5.5m, 130m, 3.9m], new Extras(Allergens: "milk", Flags: "n")),
        R("MASCARPONE", "Mascarpone|Mascarpone|Mascarpone|Mascarpone", "DAIRY", [0.4m, 0m, 42m, 0m, 3.5m, 46m], (2.2m, "none"), [0m, 4.0m, 410m, 7.5m], new Extras(Allergens: "milk", Flags: "n")),
        R("RICOTTA", "Ricotta vaccina|Cow ricotta|Kuh-Ricotta|Ricotta de vache", "DAIRY", [0.3m, 0m, 11m, 0m, 7.5m, 19.5m], (3.5m, "none"), [0m, 8.0m, 150m, 5.2m], new Extras(Allergens: "milk", Flags: "n")),
        R("CREAM_CHEESE", "Formaggio spalmabile|Cream cheese|Frischkäse|Fromage frais à tartiner", "DAIRY", [0.4m, 0m, 24m, 0m, 7.5m, 32m], (3.0m, "none"), [0m, 6.0m, 255m, 6.8m], new Extras(Allergens: "milk", Flags: "n")),
        R("SOY_DRINK", "Bevanda di soia|Soy drink|Sojadrink|Boisson au soja", "PLANT_MILK", [1m, 0m, 0m, 1.8m, 0m, 7.5m], (2.5m, "none"), [0.5m, 3.3m, 40m, 1.4m], new Extras(Allergens: "soy")),
        R("OAT_DRINK", "Bevanda di avena|Oat drink|Haferdrink|Boisson à l'avoine", "PLANT_MILK", [4m, 8m, 0m, 1.5m, 0m, 12m], (4.5m, "glucose"), [0.8m, 1.0m, 46m, 1.6m], new Extras(Allergens: "gluten")),
        R("ALMOND_DRINK", "Bevanda di mandorla|Almond drink|Mandeldrink|Boisson aux amandes", "PLANT_MILK", [1m, 0m, 0m, 1.1m, 0m, 4.5m], (3.0m, "none"), [0.3m, 0.5m, 24m, 2.2m], new Extras(Allergens: "nuts")),
        R("RICE_DRINK", "Bevanda di riso|Rice drink|Reisdrink|Boisson au riz", "PLANT_MILK", [6m, 12m, 0m, 1.0m, 0m, 13m], (7.0m, "glucose"), [0.2m, 0.3m, 47m, 1.7m]),
        R("COCONUT_MILK", "Latte di cocco|Coconut milk|Kokosmilch|Lait de coco", "PLANT_MILK", [1m, 0m, 0m, 17m, 0m, 22m], (2.8m, "none"), [0m, 1.8m, 180m, 3.1m]),
        R("COCONUT_CREAM", "Crema di cocco|Coconut cream|Kokoscreme|Crème de coco", "PLANT_MILK", [1m, 0m, 0m, 24m, 0m, 31m], (3.0m, "none"), [0m, 2.3m, 230m, 4.0m]),
        R("EGG_YOLK", "Tuorlo d'uovo pastorizzato|Pasteurized egg yolk|Pasteurisiertes Eigelb|Jaune d'œuf pasteurisé", "EGG", [0m, 0m, 0m, 27m, 0m, 50m], (0m, "none"), [0m, 16m, 320m, 6.2m], new Extras(Allergens: "eggs", Flags: "n")),
        R("EGG_WHITE", "Albume pastorizzato|Pasteurized egg white|Pasteurisiertes Eiweiss|Blanc d'œuf pasteurisé", "EGG", [0m, 0m, 0m, 0m, 0m, 12.5m], (0m, "none"), [0m, 10.9m, 48m, 3.4m], new Extras(Allergens: "eggs", Flags: "n")),
        R("EGG_WHOLE", "Uovo intero pastorizzato|Pasteurized whole egg|Pasteurisiertes Vollei|Œuf entier pasteurisé", "EGG", [0m, 0m, 0m, 10m, 0m, 25m], (0m, "none"), [0m, 12.5m, 143m, 3.9m], new Extras(Allergens: "eggs", Flags: "n")),
        R("EGG_YOLK_SUGARED", "Tuorlo zuccherato 20%|Sugared egg yolk 20%|Gezuckertes Eigelb 20%|Jaune sucré 20%", "EGG", [20m, 20m, 0m, 21.5m, 0m, 60m], (20m, "sucrose"), [0m, 12m, 300m, 6.8m], new Extras(Allergens: "eggs", Flags: "n")),
        R("EGG_POWDER", "Uovo in polvere|Egg powder|Eipulver|Œuf en poudre", "EGG", [0m, 0m, 0m, 40m, 0m, 96m], (0m, "none"), [0m, 47m, 590m, 18.0m], new Extras(Allergens: "eggs", Flags: "n")),
        R("CUSTARD_BASE", "Base crema pronta|Ready custard base|Fertige Cremebasis|Base crème prête", "BASE", [10m, 35m, 4m, 0m, 6m, 40m], (25m, "sucrose"), [1m, 4m, 220m, 8.5m], new Extras(Allergens: "milk,eggs", Flags: "n")),
        R("BASE_NEUTRAL_HOT", "Base neutra a caldo|Hot-process neutral base|Neutralbasis heiss|Base neutre à chaud", "BASE", [22m, 55m, 0m, 0m, 36m, 95m], (58m, "sucrose"), [20m, 6m, 370m, 9.0m], new Extras(Allergens: "milk", Flags: "n")),
        R("BASE_NEUTRAL_COLD", "Base neutra a freddo|Cold-process neutral base|Neutralbasis kalt|Base neutre à froid", "BASE", [18m, 45m, 4m, 2m, 20m, 94m], (60m, "sucrose"), [10m, 5m, 390m, 8.0m], new Extras(Allergens: "milk,soy", Flags: "n")),
        R("BASE_FRUIT_SORBET", "Base sorbetto|Sorbet base|Sorbetbasis|Base sorbet", "BASE", [40m, 100m, 0m, 0m, 0m, 96m], (90m, "sucrose"), [5m, 0m, 380m, 6.5m]),
    ];

    private static IReadOnlyList<GelatoReferenceRow> Sweeteners() =>
    [
        R("SUCROSE", "Saccarosio|Sucrose|Saccharose|Saccharose", "SUGAR", [100m, 100m, 0m, 0m, 0m, 100m], (100m, "sucrose"), [0m, 0m, 400m, 1.1m]),
        R("SUGAR_BROWN", "Zucchero di canna|Brown sugar|Rohrzucker|Sucre de canne", "SUGAR", [95m, 95m, 0m, 0m, 0m, 98m], (95m, "sucrose"), [0m, 0m, 390m, 2.0m]),
        R("SUGAR_MUSCOVADO", "Zucchero muscovado|Muscovado sugar|Muscovado-Zucker|Sucre muscovado", "SUGAR", [90m, 95m, 0m, 0m, 0m, 97m], (88m, "sucrose"), [0m, 0m, 380m, 3.8m]),
        R("SUGAR_COCONUT", "Zucchero di cocco|Coconut sugar|Kokosblütenzucker|Sucre de coco", "SUGAR", [75m, 90m, 0m, 0m, 0m, 97m], (80m, "sucrose"), [0m, 1m, 375m, 6.5m]),
        R("SUGAR_ICING", "Zucchero a velo|Icing sugar|Puderzucker|Sucre glace", "SUGAR", [100m, 100m, 0m, 0m, 0m, 99m], (99m, "sucrose"), [0m, 0m, 395m, 1.6m]),
        R("DEXTROSE", "Destrosio|Dextrose|Dextrose|Dextrose", "SUGAR", [70m, 190m, 0m, 0m, 0m, 92m], (92m, "glucose"), [0m, 0m, 365m, 2.1m]),
        R("FRUCTOSE", "Fruttosio|Fructose|Fruktose|Fructose", "SUGAR", [170m, 190m, 0m, 0m, 0m, 99m], (99m, "invert"), [0m, 0m, 400m, 3.2m]),
        R("GLUCOSE_DE21", "Sciroppo di glucosio disidratato DE 21|Dried glucose syrup DE 21|Glukosesirup getrocknet DE 21|Sirop de glucose déshydraté DE 21", "SUGAR", [20m, 35m, 0m, 0m, 0m, 96m], (96m, "glucose"), [0m, 0m, 380m, 2.4m]),
        R("GLUCOSE_DE30", "Sciroppo di glucosio disidratato DE 30|Dried glucose syrup DE 30|Glukosesirup getrocknet DE 30|Sirop de glucose déshydraté DE 30", "SUGAR", [30m, 55m, 0m, 0m, 0m, 96m], (96m, "glucose"), [0m, 0m, 380m, 2.4m]),
        R("GLUCOSE_DE38", "Sciroppo di glucosio disidratato DE 38|Dried glucose syrup DE 38|Glukosesirup getrocknet DE 38|Sirop de glucose déshydraté DE 38", "SUGAR", [38m, 70m, 0m, 0m, 0m, 96m], (96m, "glucose"), [0m, 0m, 380m, 2.5m]),
        R("GLUCOSE_DE60", "Sciroppo di glucosio disidratato DE 60|Dried glucose syrup DE 60|Glukosesirup getrocknet DE 60|Sirop de glucose déshydraté DE 60", "SUGAR", [60m, 115m, 0m, 0m, 0m, 96m], (96m, "glucose"), [0m, 0m, 380m, 2.7m]),
        R("GLUCOSE_LIQ_DE30", "Sciroppo di glucosio liquido DE 30|Liquid glucose syrup DE 30|Flüssiger Glukosesirup DE 30|Sirop de glucose liquide DE 30", "SUGAR", [24m, 44m, 0m, 0m, 0m, 80m], (80m, "glucose"), [0m, 0m, 320m, 1.8m]),
        R("GLUCOSE_LIQ_DE42", "Sciroppo di glucosio liquido DE 42|Liquid glucose syrup DE 42|Flüssiger Glukosesirup DE 42|Sirop de glucose liquide DE 42", "SUGAR", [34m, 62m, 0m, 0m, 0m, 80m], (80m, "glucose"), [0m, 0m, 320m, 1.8m]),
        R("INVERT_PASTE", "Zucchero invertito pasta|Invert sugar paste|Invertzuckercreme|Sucre inverti en pâte", "SUGAR", [100m, 140m, 0m, 0m, 0m, 75m], (75m, "invert"), [0m, 0m, 300m, 3.0m]),
        R("INVERT_LIQUID", "Zucchero invertito liquido|Liquid invert sugar|Flüssiger Invertzucker|Sucre inverti liquide", "SUGAR", [95m, 135m, 0m, 0m, 0m, 72m], (72m, "invert"), [0m, 0m, 290m, 2.8m]),
        R("HONEY", "Miele|Honey|Honig|Miel", "SUGAR", [130m, 190m, 0m, 0m, 0m, 80m], (78m, "invert"), [0m, 0.3m, 304m, 8.0m], new Extras(Flags: "n")),
        R("HONEY_ACACIA", "Miele di acacia|Acacia honey|Akazienhonig|Miel d'acacia", "SUGAR", [140m, 195m, 0m, 0m, 0m, 80m], (79m, "invert"), [0m, 0.3m, 304m, 11.0m], new Extras(Flags: "n")),
        R("MAPLE_SYRUP", "Sciroppo d'acero|Maple syrup|Ahornsirup|Sirop d'érable", "SUGAR", [100m, 130m, 0m, 0m, 0m, 67m], (66m, "sucrose"), [0m, 0m, 260m, 14.0m]),
        R("AGAVE_SYRUP", "Sciroppo d'agave|Agave syrup|Agavendicksaft|Sirop d'agave", "SUGAR", [140m, 200m, 0m, 0m, 0m, 76m], (75m, "invert"), [0m, 0m, 310m, 8.5m]),
        R("DATE_SYRUP", "Sciroppo di datteri|Date syrup|Dattelsirup|Sirop de dattes", "SUGAR", [75m, 125m, 0m, 0m, 0m, 70m], (68m, "invert"), [1m, 1m, 280m, 9.0m]),
        R("RICE_SYRUP", "Sciroppo di riso|Rice syrup|Reissirup|Sirop de riz", "SUGAR", [30m, 60m, 0m, 0m, 0m, 80m], (78m, "glucose"), [0m, 0.3m, 310m, 5.5m]),
        R("MOLASSES", "Melassa|Molasses|Melasse|Mélasse", "SUGAR", [70m, 110m, 0m, 0m, 0m, 78m], (55m, "sucrose"), [0m, 1m, 290m, 4.0m]),
        R("TREHALOSE", "Trealosio|Trehalose|Trehalose|Tréhalose", "SUGAR", [45m, 100m, 0m, 0m, 0m, 98m], (98m, "glucose"), [0m, 0m, 380m, 7.0m]),
        R("MALTODEXTRIN", "Maltodestrina DE 15|Maltodextrin DE 15|Maltodextrin DE 15|Maltodextrine DE 15", "SUGAR", [10m, 20m, 0m, 0m, 0m, 96m], (96m, "glucose"), [0m, 0m, 380m, 2.8m]),
        R("INULIN", "Inulina|Inulin|Inulin|Inuline", "FIBER", [10m, 10m, 0m, 0m, 0m, 96m], (5m, "none"), [90m, 0m, 150m, 9.0m]),
        R("POLYDEXTROSE", "Polidestrosio|Polydextrose|Polydextrose|Polydextrose", "FIBER", [5m, 10m, 0m, 0m, 0m, 96m], (2m, "none"), [90m, 0m, 100m, 6.0m]),
        R("ERYTHRITOL", "Eritritolo|Erythritol|Erythrit|Érythritol", "POLYOL", [70m, 280m, 0m, 0m, 0m, 99m], (0m, "sorbitol"), [0m, 0m, 20m, 8.0m]),
        R("SORBITOL", "Sorbitolo|Sorbitol|Sorbit|Sorbitol", "POLYOL", [50m, 190m, 0m, 0m, 0m, 98m], (98m, "sorbitol"), [0m, 0m, 240m, 4.5m]),
        R("XYLITOL", "Xilitolo|Xylitol|Xylit|Xylitol", "POLYOL", [100m, 270m, 0m, 0m, 0m, 99m], (0m, "sorbitol"), [0m, 0m, 240m, 9.5m]),
        R("MALTITOL", "Maltitolo|Maltitol|Maltit|Maltitol", "POLYOL", [90m, 100m, 0m, 0m, 0m, 99m], (0m, "sorbitol"), [0m, 0m, 240m, 6.0m]),
        R("ISOMALT", "Isomalto|Isomalt|Isomalt|Isomalt", "POLYOL", [50m, 60m, 0m, 0m, 0m, 99m], (0m, "sorbitol"), [0m, 0m, 200m, 7.5m]),
        R("GLYCEROL", "Glicerolo|Glycerol|Glycerin|Glycérol", "POLYOL", [60m, 370m, 0m, 0m, 0m, 99m], (0m, "sorbitol"), [0m, 0m, 400m, 5.0m]),
    ];

    private static IReadOnlyList<GelatoReferenceRow> Stabilizers() =>
    [
        R("LBG", "Farina di semi di carrube|Locust bean gum|Johannisbrotkernmehl|Gomme de caroube", "STABILIZER", [0m, 0m, 0m, 0m, 0m, 90m], (0m, "none"), [80m, 5m, 20m, 22.0m]),
        R("GUAR", "Gomma di guar|Guar gum|Guarkernmehl|Gomme de guar", "STABILIZER", [0m, 0m, 0m, 0m, 0m, 90m], (0m, "none"), [80m, 5m, 20m, 12.0m]),
        R("TARA", "Gomma di tara|Tara gum|Tarakernmehl|Gomme de tara", "STABILIZER", [0m, 0m, 0m, 0m, 0m, 90m], (0m, "none"), [80m, 4m, 20m, 25.0m]),
        R("XANTHAN", "Gomma xantana|Xanthan gum|Xanthan|Gomme xanthane", "STABILIZER", [0m, 0m, 0m, 0m, 0m, 92m], (0m, "none"), [80m, 0m, 10m, 28.0m]),
        R("PECTIN_HM", "Pectina HM|HM pectin|HM-Pektin|Pectine HM", "STABILIZER", [0m, 0m, 0m, 0m, 0m, 92m], (0m, "none"), [75m, 2m, 15m, 30.0m]),
        R("PECTIN_NH", "Pectina NH|NH pectin|NH-Pektin|Pectine NH", "STABILIZER", [0m, 0m, 0m, 0m, 0m, 92m], (0m, "none"), [75m, 2m, 15m, 34.0m]),
        R("AGAR", "Agar-agar|Agar-agar|Agar-Agar|Agar-agar", "STABILIZER", [0m, 0m, 0m, 0m, 0m, 90m], (0m, "none"), [75m, 2m, 15m, 85.0m]),
        R("CARRAGEENAN", "Carragenina|Carrageenan|Carrageen|Carraghénane", "STABILIZER", [0m, 0m, 0m, 0m, 0m, 90m], (0m, "none"), [60m, 2m, 20m, 26.0m]),
        R("CMC", "Carbossimetilcellulosa|Carboxymethyl cellulose|Carboxymethylcellulose|Carboxyméthylcellulose", "STABILIZER", [0m, 0m, 0m, 0m, 0m, 94m], (0m, "none"), [0m, 0m, 0m, 14.0m]),
        R("ALGINATE", "Alginato di sodio|Sodium alginate|Natriumalginat|Alginate de sodium", "STABILIZER", [0m, 0m, 0m, 0m, 0m, 90m], (0m, "none"), [60m, 0m, 20m, 24.0m]),
        R("GELATIN_200", "Gelatina 200 Bloom|Gelatin 200 Bloom|Gelatine 200 Bloom|Gélatine 200 Bloom", "STABILIZER", [0m, 0m, 0m, 0m, 0m, 90m], (0m, "none"), [0m, 87m, 350m, 22.0m], new Extras(Flags: "n")),
        R("STAB_NEUTRAL_DAIRY", "Neutro per gelato al latte|Dairy gelato stabilizer|Stabilisator für Milchglace|Stabilisant pour glace au lait", "STABILIZER", [10m, 10m, 0m, 0m, 0m, 96m], (10m, "sucrose"), [60m, 0m, 200m, 14.0m], new Extras(Allergens: "milk", Flags: "n")),
        R("STAB_NEUTRAL_FRUIT", "Neutro per sorbetto|Sorbet stabilizer|Stabilisator für Sorbet|Stabilisant pour sorbet", "STABILIZER", [10m, 10m, 0m, 0m, 0m, 96m], (10m, "sucrose"), [70m, 0m, 150m, 13.0m]),
        R("EMULSIFIER_MDG", "Mono e digliceridi|Mono- and diglycerides|Mono- und Diglyceride|Mono- et diglycérides", "STABILIZER", [0m, 0m, 0m, 98m, 0m, 99m], (0m, "none"), [0m, 0m, 880m, 7.0m]),
        R("LECITHIN_SOY", "Lecitina di soia|Soy lecithin|Sojalecithin|Lécithine de soja", "STABILIZER", [0m, 0m, 0m, 95m, 0m, 98m], (0m, "none"), [0m, 0m, 760m, 9.0m], new Extras(Allergens: "soy")),
        R("LECITHIN_SUNFLOWER", "Lecitina di girasole|Sunflower lecithin|Sonnenblumenlecithin|Lécithine de tournesol", "STABILIZER", [0m, 0m, 0m, 95m, 0m, 98m], (0m, "none"), [0m, 0m, 760m, 16.0m]),
        R("CORN_STARCH", "Amido di mais|Corn starch|Maisstärke|Fécule de maïs", "STABILIZER", [0m, 0m, 0m, 0m, 0m, 88m], (0m, "none"), [1m, 0.3m, 350m, 2.2m]),
        R("RICE_STARCH", "Amido di riso|Rice starch|Reisstärke|Amidon de riz", "STABILIZER", [0m, 0m, 0m, 0m, 0m, 88m], (0m, "none"), [1m, 0.3m, 350m, 5.0m]),
        R("POTATO_STARCH", "Fecola di patate|Potato starch|Kartoffelstärke|Fécule de pomme de terre", "STABILIZER", [0m, 0m, 0m, 0m, 0m, 82m], (0m, "none"), [1m, 0.1m, 340m, 3.0m]),
    ];

    private static IReadOnlyList<GelatoReferenceRow> NutsAndSeeds() =>
    [
        R("PASTE_PISTACHIO_BRONTE", "Pasta pistacchio di Bronte DOP 100%|Bronte DOP pistachio paste 100%|Pistazienpaste Bronte DOP 100%|Pâte de pistache de Bronte DOP 100%", "NUT_PASTE", [1m, 6m, 0m, 52m, 0m, 98m], (4m, "sucrose"), [10m, 22m, 600m, 85.0m], new Extras(Allergens: "nuts")),
        R("PASTE_PISTACHIO_IRAN", "Pasta pistacchio 100%|Pistachio paste 100%|Pistazienpaste 100%|Pâte de pistache 100%", "NUT_PASTE", [1m, 6m, 0m, 50m, 0m, 98m], (4m, "sucrose"), [10m, 21m, 590m, 38.0m], new Extras(Allergens: "nuts")),
        R("PASTE_PISTACHIO_SWEET", "Pasta pistacchio zuccherata 50%|Sweetened pistachio paste 50%|Gezuckerte Pistazienpaste 50%|Pâte de pistache sucrée 50%", "NUT_PASTE", [55m, 60m, 0m, 28m, 0m, 98m], (50m, "sucrose"), [5m, 11m, 530m, 28.0m], new Extras(Allergens: "nuts")),
        R("PASTE_HAZELNUT_IGP", "Pasta nocciola Piemonte IGP 100%|Piedmont IGP hazelnut paste 100%|Haselnusspaste Piemont IGP 100%|Pâte de noisette du Piémont IGP 100%", "NUT_PASTE", [1m, 4m, 0m, 62m, 0m, 99m], (4m, "sucrose"), [9m, 15m, 640m, 36.0m], new Extras(Allergens: "nuts")),
        R("PASTE_HAZELNUT_ROASTED", "Pasta nocciola tostata 100%|Roasted hazelnut paste 100%|Geröstete Haselnusspaste 100%|Pâte de noisette torréfiée 100%", "NUT_PASTE", [1m, 4m, 0m, 62m, 0m, 99m], (4m, "sucrose"), [9m, 15m, 640m, 24.0m], new Extras(Allergens: "nuts")),
        R("PASTE_HAZELNUT_SWEET", "Pasta nocciola zuccherata 50%|Sweetened hazelnut paste 50%|Gezuckerte Haselnusspaste 50%|Pâte de noisette sucrée 50%", "NUT_PASTE", [55m, 60m, 0m, 32m, 0m, 99m], (50m, "sucrose"), [5m, 7m, 560m, 18.0m], new Extras(Allergens: "nuts")),
        R("PASTE_ALMOND", "Pasta di mandorla 100%|Almond paste 100%|Mandelpaste 100%|Pâte d'amande 100%", "NUT_PASTE", [1m, 4m, 0m, 52m, 0m, 98m], (4m, "sucrose"), [12m, 21m, 610m, 22.0m], new Extras(Allergens: "nuts")),
        R("PASTE_ALMOND_BITTER", "Pasta di mandorla amara|Bitter almond paste|Bittere Mandelpaste|Pâte d'amande amère", "NUT_PASTE", [1m, 4m, 0m, 50m, 0m, 98m], (4m, "sucrose"), [12m, 21m, 600m, 30.0m], new Extras(Allergens: "nuts")),
        R("PASTE_WALNUT", "Pasta di noci|Walnut paste|Walnusspaste|Pâte de noix", "NUT_PASTE", [1m, 3m, 0m, 65m, 0m, 98m], (3m, "sucrose"), [7m, 15m, 680m, 26.0m], new Extras(Allergens: "nuts")),
        R("PASTE_CASHEW", "Pasta di anacardi|Cashew paste|Cashewpaste|Pâte de noix de cajou", "NUT_PASTE", [3m, 8m, 0m, 46m, 0m, 98m], (6m, "sucrose"), [3m, 18m, 590m, 24.0m], new Extras(Allergens: "nuts")),
        R("PASTE_PINE_NUT", "Pasta di pinoli|Pine nut paste|Pinienkernpaste|Pâte de pignons", "NUT_PASTE", [1m, 3m, 0m, 65m, 0m, 97m], (3m, "sucrose"), [4m, 14m, 670m, 70.0m], new Extras(Allergens: "nuts")),
        R("PASTE_MACADAMIA", "Pasta di macadamia|Macadamia paste|Macadamiapaste|Pâte de macadamia", "NUT_PASTE", [1m, 4m, 0m, 75m, 0m, 99m], (4m, "sucrose"), [8m, 8m, 720m, 45.0m], new Extras(Allergens: "nuts")),
        R("PASTE_PECAN", "Pasta di noci pecan|Pecan paste|Pekannusspaste|Pâte de noix de pécan", "NUT_PASTE", [1m, 4m, 0m, 70m, 0m, 98m], (4m, "sucrose"), [10m, 9m, 690m, 40.0m], new Extras(Allergens: "nuts")),
        R("PASTE_PEANUT", "Pasta di arachidi|Peanut paste|Erdnusspaste|Pâte d'arachide", "NUT_PASTE", [1m, 5m, 0m, 50m, 0m, 99m], (5m, "sucrose"), [8m, 25m, 590m, 9.0m], new Extras(Allergens: "peanuts")),
        R("PASTE_PEANUT_SWEET", "Burro di arachidi zuccherato|Sweetened peanut butter|Gezuckerte Erdnussbutter|Beurre de cacahuète sucré", "NUT_PASTE", [10m, 12m, 0m, 46m, 0m, 99m], (10m, "sucrose"), [6m, 22m, 600m, 8.0m], new Extras(Allergens: "peanuts")),
        R("PASTE_SESAME", "Tahina|Tahini|Tahini|Tahini", "NUT_PASTE", [0m, 2m, 0m, 56m, 0m, 98m], (0.5m, "none"), [9m, 17m, 640m, 12.0m], new Extras(Allergens: "sesame")),
        R("PASTE_SESAME_BLACK", "Tahina nera|Black tahini|Schwarzes Tahini|Tahini noir", "NUT_PASTE", [0m, 2m, 0m, 55m, 0m, 98m], (0.5m, "none"), [10m, 18m, 630m, 18.0m], new Extras(Allergens: "sesame")),
        R("PASTE_SUNFLOWER", "Pasta di semi di girasole|Sunflower seed paste|Sonnenblumenkernpaste|Pâte de graines de tournesol", "NUT_PASTE", [1m, 3m, 0m, 52m, 0m, 98m], (2m, "none"), [9m, 21m, 600m, 10.0m]),
        R("PASTE_PUMPKIN_SEED", "Pasta di semi di zucca|Pumpkin seed paste|Kürbiskernpaste|Pâte de graines de courge", "NUT_PASTE", [1m, 3m, 0m, 50m, 0m, 98m], (1m, "none"), [6m, 30m, 580m, 16.0m]),
        R("PASTE_CHESTNUT", "Crema di castagne|Chestnut cream|Maronencreme|Crème de marrons", "NUT_PASTE", [45m, 50m, 0m, 1m, 0m, 70m], (42m, "sucrose"), [4m, 2m, 270m, 7.0m]),
        R("PASTE_MARZIPAN", "Marzapane 50%|Marzipan 50%|Marzipan 50%|Massepain 50%", "NUT_PASTE", [50m, 55m, 0m, 26m, 0m, 92m], (48m, "sucrose"), [7m, 9m, 470m, 14.0m], new Extras(Allergens: "nuts")),
        R("PASTE_PRALINE_HAZELNUT", "Pralinato nocciola 50%|Hazelnut praline 50%|Haselnusspraliné 50%|Praliné noisette 50%", "NUT_PASTE", [50m, 55m, 0m, 32m, 0m, 99m], (48m, "sucrose"), [5m, 7m, 570m, 16.0m], new Extras(Allergens: "nuts")),
        R("PASTE_PRALINE_ALMOND", "Pralinato mandorla 50%|Almond praline 50%|Mandelpraliné 50%|Praliné amande 50%", "NUT_PASTE", [50m, 55m, 0m, 30m, 0m, 99m], (48m, "sucrose"), [6m, 10m, 560m, 15.0m], new Extras(Allergens: "nuts")),
        R("PASTE_GIANDUJA", "Pasta gianduia|Gianduja paste|Gianduja-Paste|Pâte gianduja", "NUT_PASTE", [45m, 48m, 3m, 38m, 6m, 99m], (44m, "sucrose"), [4m, 8m, 570m, 17.0m], new Extras(Allergens: "nuts,milk", Flags: "n")),
        R("NUT_PISTACHIO_CHOPPED", "Granella di pistacchio|Chopped pistachio|Pistazienkrokant|Pistaches concassées", "NUT_PASTE", [1m, 5m, 0m, 45m, 0m, 96m], (6m, "sucrose"), [10m, 20m, 560m, 40.0m], new Extras(Allergens: "nuts")),
        R("NUT_HAZELNUT_CHOPPED", "Granella di nocciola|Chopped hazelnut|Haselnusskrokant|Noisettes concassées", "NUT_PASTE", [1m, 4m, 0m, 60m, 0m, 97m], (4m, "sucrose"), [9m, 15m, 630m, 18.0m], new Extras(Allergens: "nuts")),
        R("NUT_ALMOND_FLOUR", "Farina di mandorle|Almond flour|Mandelmehl|Poudre d'amande", "NUT_PASTE", [1m, 4m, 0m, 50m, 0m, 97m], (4m, "sucrose"), [12m, 21m, 580m, 14.0m], new Extras(Allergens: "nuts")),
        R("NUT_COCONUT_SHREDDED", "Cocco rapé|Shredded coconut|Kokosraspeln|Noix de coco râpée", "NUT_PASTE", [1m, 3m, 0m, 62m, 0m, 97m], (7m, "sucrose"), [16m, 6m, 650m, 6.0m]),
    ];

    private static IEnumerable<GelatoReferenceRow> Chocolate()
    {
        (string Code, string Names, int Sugar, int Mass, int Butter, int Slng, int MilkFat, string Allergens)[] couverts =
        [
            ("CHOC_DARK_99", "Cioccolato fondente 99%|Dark chocolate 99%|Zartbitterschokolade 99%|Chocolat noir 99%", 1, 90, 9, 0, 0, "soy"),
            ("CHOC_DARK_85", "Cioccolato fondente 85%|Dark chocolate 85%|Zartbitterschokolade 85%|Chocolat noir 85%", 14, 70, 15, 0, 0, "soy"),
            ("CHOC_DARK_80", "Cioccolato fondente 80%|Dark chocolate 80%|Zartbitterschokolade 80%|Chocolat noir 80%", 19, 65, 15, 0, 0, "soy"),
            ("CHOC_DARK_70", "Cioccolato fondente 70%|Dark chocolate 70%|Zartbitterschokolade 70%|Chocolat noir 70%", 29, 55, 15, 0, 0, "soy"),
            ("CHOC_DARK_64", "Cioccolato fondente 64%|Dark chocolate 64%|Zartbitterschokolade 64%|Chocolat noir 64%", 35, 49, 15, 0, 0, "soy"),
            ("CHOC_DARK_60", "Cioccolato fondente 60%|Dark chocolate 60%|Zartbitterschokolade 60%|Chocolat noir 60%", 39, 46, 14, 0, 0, "soy"),
            ("CHOC_DARK_55", "Cioccolato fondente 55%|Dark chocolate 55%|Zartbitterschokolade 55%|Chocolat noir 55%", 44, 41, 14, 0, 0, "soy"),
            ("CHOC_DARK_52", "Cioccolato fondente 52%|Dark chocolate 52%|Zartbitterschokolade 52%|Chocolat noir 52%", 47, 39, 13, 0, 0, "soy"),
            ("CHOC_MILK_45", "Cioccolato al latte 45%|Milk chocolate 45%|Milchschokolade 45%|Chocolat au lait 45%", 38, 30, 15, 14, 3, "milk,soy"),
            ("CHOC_MILK_40", "Cioccolato al latte 40%|Milk chocolate 40%|Milchschokolade 40%|Chocolat au lait 40%", 42, 26, 14, 15, 4, "milk,soy"),
            ("CHOC_MILK_38", "Cioccolato al latte 38%|Milk chocolate 38%|Milchschokolade 38%|Chocolat au lait 38%", 44, 24, 14, 16, 4, "milk,soy"),
            ("CHOC_MILK_35", "Cioccolato al latte 35%|Milk chocolate 35%|Milchschokolade 35%|Chocolat au lait 35%", 46, 22, 13, 17, 5, "milk,soy"),
            ("CHOC_MILK_33", "Cioccolato al latte 33%|Milk chocolate 33%|Milchschokolade 33%|Chocolat au lait 33%", 48, 20, 13, 18, 5, "milk,soy"),
            ("CHOC_WHITE_33", "Cioccolato bianco 33%|White chocolate 33%|Weisse Schokolade 33%|Chocolat blanc 33%", 45, 0, 33, 20, 3, "milk,soy"),
            ("CHOC_WHITE_30", "Cioccolato bianco 30%|White chocolate 30%|Weisse Schokolade 30%|Chocolat blanc 30%", 48, 0, 30, 20, 3, "milk,soy"),
            ("CHOC_WHITE_28", "Cioccolato bianco 28%|White chocolate 28%|Weisse Schokolade 28%|Chocolat blanc 28%", 50, 0, 28, 19, 3, "milk,soy"),
            ("CHOC_RUBY", "Cioccolato ruby|Ruby chocolate|Ruby-Schokolade|Chocolat ruby", 47, 0, 37, 17, 2, "milk,soy"),
            ("CHOC_BLOND", "Cioccolato biondo caramellato|Caramelized blond chocolate|Karamellisierte blonde Schokolade|Chocolat blond caramélisé", 43, 0, 33, 22, 3, "milk,soy"),
            ("CHOC_VEGAN_DARK", "Cioccolato fondente vegano 60%|Vegan dark chocolate 60%|Vegane Zartbitterschokolade 60%|Chocolat noir vegan 60%", 38, 46, 14, 0, 0, string.Empty),
            ("CHOC_GIANDUJA_MILK", "Gianduia al latte|Milk gianduja|Milch-Gianduja|Gianduja au lait", 42, 8, 22, 10, 3, "milk,nuts,soy"),
        ];

        foreach (var (code, names, sugar, mass, butter, slng, milkFat, allergens) in couverts)
        {
            var fat = butter + (mass * 0.54m) + milkFat;
            yield return R(
                code,
                names,
                "CHOCOLATE",
                [sugar, sugar, milkFat, GelatoMath.Round(fat - milkFat, 1), slng, 99m],
                (sugar, "sucrose"),
                [GelatoMath.Round(mass * 0.3m, 1), GelatoMath.Round((mass * 0.14m) + (slng * 0.36m), 1), GelatoMath.Round((fat * 9m) + (sugar * 4m) + 40m, 0), 6m + (mass * 0.06m) + (slng > 0 ? 0m : 1m)],
                new Extras(
                    Allergens: allergens,
                    Flags: slng > 0 ? "n" : string.Empty,
                    CocoaButter: GelatoMath.Round(butter + (mass * 0.54m), 1),
                    CocoaMass: mass));
        }

        yield return R("COCOA_POWDER_10", "Cacao in polvere 10-12%|Cocoa powder 10-12%|Kakaopulver 10-12%|Cacao en poudre 10-12%", "CHOCOLATE", [0m, 0m, 0m, 11m, 0m, 96m], (0m, "none"), [28m, 20m, 340m, 7.0m], new Extras(CocoaButter: 11m, CocoaMass: 85m));
        yield return R("COCOA_POWDER_22", "Cacao in polvere 22-24%|Cocoa powder 22-24%|Kakaopulver 22-24%|Cacao en poudre 22-24%", "CHOCOLATE", [0m, 0m, 0m, 23m, 0m, 97m], (0m, "none"), [26m, 19m, 400m, 9.0m], new Extras(CocoaButter: 23m, CocoaMass: 90m));
        yield return R("COCOA_BUTTER", "Burro di cacao|Cocoa butter|Kakaobutter|Beurre de cacao", "CHOCOLATE", [0m, 0m, 0m, 99.5m, 0m, 99.5m], (0m, "none"), [0m, 0m, 900m, 16.0m], new Extras(CocoaButter: 100m, CocoaMass: 0m));
        yield return R("COCOA_MASS", "Pasta di cacao|Cocoa mass|Kakaomasse|Masse de cacao", "CHOCOLATE", [0m, 0m, 0m, 54m, 0m, 99m], (0m, "none"), [14m, 14m, 560m, 11.0m], new Extras(CocoaButter: 54m, CocoaMass: 100m));
        yield return R("COCOA_NIBS", "Granella di cacao|Cocoa nibs|Kakaonibs|Grué de cacao", "CHOCOLATE", [0m, 0m, 0m, 50m, 0m, 98m], (0m, "none"), [33m, 14m, 550m, 14.0m], new Extras(CocoaButter: 50m, CocoaMass: 100m));
        yield return R("CHOC_CHIPS_BAKE", "Gocce di cioccolato da forno|Baking chocolate chips|Backschokoladentropfen|Pépites de chocolat à cuire", "CHOCOLATE", [40m, 40m, 0m, 28m, 0m, 99m], (40m, "sucrose"), [8m, 5m, 500m, 8.0m], new Extras(Allergens: "soy"));
        yield return R("CHOC_SPREAD", "Crema spalmabile al cacao e nocciole|Cocoa hazelnut spread|Kakao-Haselnuss-Aufstrich|Pâte à tartiner cacao noisette", "CHOCOLATE", [56m, 58m, 0.5m, 31m, 2m, 98m], (55m, "sucrose"), [3m, 6m, 540m, 6.0m], new Extras(Allergens: "milk,nuts,soy", Flags: "n"));
    }

    private static IReadOnlyList<GelatoReferenceRow> Flavorings() =>
    [
        R("VANILLA_EXTRACT", "Estratto di vaniglia|Vanilla extract|Vanilleextrakt|Extrait de vanille", "FLAVOR", [8m, 70m, 0m, 0m, 0m, 30m], (8m, "sucrose"), [0m, 0m, 280m, 120.0m]),
        R("VANILLA_BEAN", "Baccello di vaniglia|Vanilla bean|Vanilleschote|Gousse de vanille", "FLAVOR", [0m, 0m, 0m, 0m, 0m, 80m], (0m, "none"), [0m, 0m, 280m, 900.0m]),
        R("VANILLA_PASTE", "Pasta di vaniglia|Vanilla bean paste|Vanillepaste|Pâte de vanille", "FLAVOR", [60m, 70m, 0m, 0m, 0m, 78m], (60m, "sucrose"), [0m, 0m, 270m, 160.0m]),
        R("COFFEE_ESPRESSO", "Caffè espresso|Espresso coffee|Espresso|Café expresso", "FLAVOR", [0m, 0m, 0m, 0m, 0m, 2m], (0m, "none"), [0m, 0.1m, 2m, 5.0m]),
        R("COFFEE_PASTE", "Pasta di caffè|Coffee paste|Kaffeepaste|Pâte de café", "FLAVOR", [40m, 55m, 0m, 1m, 0m, 75m], (40m, "sucrose"), [0m, 3m, 250m, 22.0m]),
        R("COFFEE_INSTANT", "Caffè solubile|Instant coffee|Instantkaffee|Café soluble", "FLAVOR", [0m, 0m, 0m, 0.5m, 0m, 96m], (0m, "none"), [0m, 12m, 350m, 38.0m]),
        R("MATCHA", "Tè matcha|Matcha tea|Matcha-Tee|Thé matcha", "FLAVOR", [0m, 0m, 0m, 5m, 0m, 95m], (0m, "none"), [38m, 30m, 320m, 120.0m]),
        R("TEA_EARL_GREY", "Infuso tè Earl Grey|Earl Grey tea infusion|Earl-Grey-Aufguss|Infusion de thé Earl Grey", "FLAVOR", [0m, 0m, 0m, 0m, 0m, 1m], (0m, "none"), [0m, 0m, 1m, 40.0m]),
        R("CINNAMON", "Cannella in polvere|Ground cinnamon|Zimtpulver|Cannelle en poudre", "FLAVOR", [0m, 0m, 0m, 1m, 0m, 90m], (0m, "none"), [53m, 4m, 250m, 30.0m]),
        R("GINGER", "Zenzero in polvere|Ground ginger|Ingwerpulver|Gingembre en poudre", "FLAVOR", [0m, 0m, 0m, 4m, 0m, 90m], (0m, "none"), [14m, 9m, 335m, 28.0m]),
        R("SAFFRON", "Zafferano|Saffron|Safran|Safran", "FLAVOR", [0m, 0m, 0m, 6m, 0m, 88m], (0m, "none"), [4m, 11m, 310m, 9000.0m]),
        R("MINT_FRESH", "Menta fresca|Fresh mint|Frische Minze|Menthe fraîche", "FLAVOR", [0m, 0m, 0m, 0.7m, 0m, 14m], (0m, "none"), [8m, 3.8m, 44m, 18.0m]),
        R("BASIL_FRESH", "Basilico fresco|Fresh basil|Frisches Basilikum|Basilic frais", "FLAVOR", [0m, 0m, 0m, 0.6m, 0m, 9m], (0m, "none"), [1.6m, 3.2m, 23m, 14.0m]),
        R("ROSEMARY", "Rosmarino|Rosemary|Rosmarin|Romarin", "FLAVOR", [0m, 0m, 0m, 5m, 0m, 32m], (0m, "none"), [14m, 3.3m, 131m, 20.0m]),
        R("LICORICE", "Liquirizia pura|Pure licorice|Reine Lakritze|Réglisse pure", "FLAVOR", [25m, 30m, 0m, 0m, 0m, 80m], (25m, "sucrose"), [3m, 3m, 300m, 24.0m], new Extras(Allergens: "gluten")),
        R("OIL_OLIVE_EVO", "Olio extravergine d'oliva|Extra virgin olive oil|Natives Olivenöl extra|Huile d'olive vierge extra", "FLAVOR", [0m, 0m, 0m, 100m, 0m, 100m], (0m, "none"), [0m, 0m, 884m, 12.0m]),
        R("OIL_SUNFLOWER", "Olio di girasole|Sunflower oil|Sonnenblumenöl|Huile de tournesol", "FLAVOR", [0m, 0m, 0m, 100m, 0m, 100m], (0m, "none"), [0m, 0m, 884m, 2.5m]),
        R("BALSAMIC", "Aceto balsamico di Modena IGP|Balsamic vinegar of Modena PGI|Aceto Balsamico di Modena g.g.A.|Vinaigre balsamique de Modène IGP", "FLAVOR", [20m, 30m, 0m, 0m, 0m, 25m], (20m, "invert"), [0m, 0.5m, 88m, 14.0m], new Extras(Allergens: "sulphites")),
        R("CHEESE_GORGONZOLA", "Gorgonzola DOP|Gorgonzola PDO|Gorgonzola g.U.|Gorgonzola AOP", "SAVORY", [0m, 0m, 27m, 0m, 3m, 40m], (0m, "none"), [0m, 19m, 340m, 14.0m], new Extras(Allergens: "milk", Flags: "n")),
        R("CHEESE_PARMESAN", "Parmigiano Reggiano DOP 24 mesi|Parmigiano Reggiano PDO 24 months|Parmigiano Reggiano g.U. 24 Monate|Parmigiano Reggiano AOP 24 mois", "SAVORY", [0m, 0m, 28m, 0m, 5m, 68m], (0m, "none"), [0m, 33m, 392m, 24.0m], new Extras(Allergens: "milk", Flags: "n")),
        R("CHEESE_PECORINO", "Pecorino romano DOP|Pecorino romano PDO|Pecorino Romano g.U.|Pecorino romano AOP", "SAVORY", [0m, 0m, 29m, 0m, 5m, 70m], (0m, "none"), [0m, 28m, 387m, 19.0m], new Extras(Allergens: "milk", Flags: "n")),
        R("CHEESE_BURRATA", "Burrata|Burrata|Burrata|Burrata", "SAVORY", [0m, 0m, 24m, 0m, 5m, 36m], (1m, "none"), [0m, 15m, 290m, 12.0m], new Extras(Allergens: "milk", Flags: "n")),
        R("TOMATO_CONCENTRATE", "Concentrato di pomodoro|Tomato paste|Tomatenmark|Concentré de tomate", "SAVORY", [20m, 25m, 0m, 0.5m, 0m, 28m], (14m, "invert"), [4m, 4.3m, 82m, 3.0m]),
        R("PEPPER_BLACK", "Pepe nero|Black pepper|Schwarzer Pfeffer|Poivre noir", "SAVORY", [0m, 0m, 0m, 3m, 0m, 90m], (0m, "none"), [26m, 10m, 250m, 25.0m]),
        R("SALT_FINE", "Sale fino|Fine salt|Feines Salz|Sel fin", "SAVORY", [0m, 600m, 0m, 0m, 0m, 100m], (0m, "none"), [0m, 0m, 0m, 0.5m]),
        R("SALT_FLEUR", "Fior di sale|Fleur de sel|Fleur de Sel|Fleur de sel", "SAVORY", [0m, 600m, 0m, 0m, 0m, 100m], (0m, "none"), [0m, 0m, 0m, 14.0m]),
        R("ANCHOVY_PASTE", "Colatura di alici|Anchovy sauce|Sardellensauce|Colatura d'anchois", "SAVORY", [0m, 100m, 0m, 0.5m, 0m, 35m], (0m, "none"), [0m, 12m, 70m, 40.0m], new Extras(Allergens: "fish", Flags: "n")),
        R("BACON_SMOKED", "Pancetta affumicata|Smoked bacon|Geräucherter Speck|Poitrine fumée", "SAVORY", [0m, 0m, 0m, 40m, 0m, 52m], (0m, "none"), [0m, 14m, 420m, 12.0m], new Extras(Flags: "n")),
        R("CARAMEL_SALTED", "Caramello salato|Salted caramel|Salzkaramell|Caramel au sel", "SAUCE", [70m, 80m, 6m, 4m, 6m, 78m], (60m, "sucrose"), [0m, 1.5m, 360m, 7.0m], new Extras(Allergens: "milk", Flags: "n")),
        R("DULCE_DE_LECHE", "Dulce de leche|Dulce de leche|Dulce de leche|Dulce de leche", "SAUCE", [60m, 70m, 6.5m, 0m, 9m, 71m], (55m, "sucrose"), [0m, 6m, 320m, 6.5m], new Extras(Allergens: "milk", Flags: "n")),
        R("CARAMEL_SAUCE", "Salsa caramello|Caramel sauce|Karamellsauce|Sauce caramel", "SAUCE", [75m, 90m, 0m, 3m, 0m, 75m], (70m, "sucrose"), [0m, 0.5m, 320m, 6.0m], new Extras(Allergens: "milk", Flags: "n")),
        R("AMARENA_SAUCE", "Salsa all'amarena|Sour cherry sauce|Sauerkirschsauce|Sauce à la griotte", "SAUCE", [55m, 80m, 0m, 0m, 0m, 68m], (62m, "invert"), [1m, 0.5m, 260m, 8.0m]),
        R("CHOCOLATE_SAUCE", "Salsa al cioccolato|Chocolate sauce|Schokoladensauce|Sauce au chocolat", "SAUCE", [55m, 60m, 0m, 6m, 0m, 65m], (50m, "glucose"), [2m, 2m, 270m, 5.0m], new Extras(Allergens: "soy")),
        R("RASPBERRY_RIPPLE", "Variegatura al lampone|Raspberry ripple|Himbeer-Ripple|Coulis de framboise ripple", "SAUCE", [50m, 75m, 0m, 0m, 0m, 62m], (58m, "invert"), [2m, 0.5m, 240m, 7.0m]),
        R("PISTACHIO_RIPPLE", "Variegatura al pistacchio|Pistachio ripple|Pistazien-Ripple|Ripple à la pistache", "SAUCE", [45m, 55m, 0m, 18m, 0m, 90m], (42m, "sucrose"), [4m, 6m, 480m, 30.0m], new Extras(Allergens: "nuts")),
        R("HAZELNUT_RIPPLE", "Variegatura alla nocciola|Hazelnut ripple|Haselnuss-Ripple|Ripple à la noisette", "SAUCE", [45m, 50m, 0m, 22m, 0m, 92m], (42m, "sucrose"), [3m, 5m, 500m, 14.0m], new Extras(Allergens: "nuts")),
        R("COOKIE_CRUMBLE", "Crumble di frollini|Shortbread crumble|Mürbeteig-Streusel|Crumble sablé", "CRUMBLE", [25m, 28m, 8m, 8m, 2m, 96m], (25m, "sucrose"), [2m, 6m, 460m, 7.0m], new Extras(Allergens: "gluten,milk,eggs", Flags: "n")),
        R("BISCUIT_CRUMBS", "Briciole di biscotto|Biscuit crumbs|Kekskrümel|Miettes de biscuit", "CRUMBLE", [22m, 25m, 3m, 12m, 0m, 97m], (22m, "sucrose"), [3m, 7m, 450m, 4.5m], new Extras(Allergens: "gluten,milk", Flags: "n")),
        R("AMARETTI_CRUMBS", "Amaretti sbriciolati|Crushed amaretti|Zerkleinerte Amaretti|Amaretti émiettés", "CRUMBLE", [60m, 65m, 0m, 15m, 0m, 96m], (55m, "sucrose"), [4m, 8m, 430m, 14.0m], new Extras(Allergens: "nuts,eggs", Flags: "n")),
        R("MERINGUE_CRUMBS", "Meringa sbriciolata|Crushed meringue|Zerkleinerte Meringue|Meringue émiettée", "CRUMBLE", [95m, 95m, 0m, 0m, 0m, 98m], (95m, "sucrose"), [0m, 4m, 390m, 9.0m], new Extras(Allergens: "eggs", Flags: "n")),
        R("WAFER_CRUMBS", "Cialda sbriciolata|Crushed wafer|Zerkleinerte Waffel|Gaufrette émiettée", "CRUMBLE", [5m, 6m, 0m, 8m, 0m, 96m], (5m, "sucrose"), [3m, 9m, 430m, 6.0m], new Extras(Allergens: "gluten")),
        R("CANNOLI_SHELL", "Scorza di cannolo|Cannoli shell|Cannoli-Hülle|Coque de cannoli", "CRUMBLE", [8m, 8m, 0m, 18m, 0m, 96m], (8m, "sucrose"), [3m, 9m, 470m, 8.0m], new Extras(Allergens: "gluten")),
        R("BRIOCHE_CRUMBS", "Brioche sbriciolata|Brioche crumbs|Briochekrümel|Brioche émiettée", "CRUMBLE", [10m, 12m, 3m, 8m, 3m, 80m], (10m, "sucrose"), [2m, 8m, 380m, 5.0m], new Extras(Allergens: "gluten,milk,eggs", Flags: "n")),
        R("CORNFLAKES", "Fiocchi di mais|Cornflakes|Cornflakes|Corn-flakes", "CRUMBLE", [8m, 8m, 0m, 1m, 0m, 96m], (8m, "sucrose"), [3m, 7m, 375m, 4.0m], new Extras(Allergens: "gluten")),
        R("CANDIED_ORANGE", "Arancia candita|Candied orange|Kandierte Orange|Orange confite", "CRUMBLE", [60m, 80m, 0m, 0m, 0m, 75m], (70m, "invert"), [2m, 0.5m, 290m, 9.0m]),
        R("RAISINS", "Uvetta|Raisins|Rosinen|Raisins secs", "CRUMBLE", [70m, 100m, 0m, 0m, 0m, 82m], (65m, "invert"), [4m, 3m, 300m, 6.0m], new Extras(Allergens: "sulphites")),
        R("LIQUEUR_RUM", "Rum|Rum|Rum|Rhum", "LIQUEUR", [0m, 700m, 0m, 0m, 0m, 0m], (0m, "none"), [0m, 0m, 230m, 20.0m]),
        R("LIQUEUR_AMARETTO", "Liquore amaretto|Amaretto liqueur|Amaretto-Likör|Liqueur d'amaretto", "LIQUEUR", [30m, 450m, 0m, 0m, 0m, 28m], (28m, "sucrose"), [0m, 0m, 300m, 14.0m], new Extras(Allergens: "nuts")),
        R("LIQUEUR_LIMONCELLO", "Limoncello|Limoncello|Limoncello|Limoncello", "LIQUEUR", [30m, 450m, 0m, 0m, 0m, 28m], (28m, "sucrose"), [0m, 0m, 280m, 12.0m]),
        R("LIQUEUR_MARSALA", "Marsala secco|Dry Marsala|Trockener Marsala|Marsala sec", "LIQUEUR", [3m, 330m, 0m, 0m, 0m, 5m], (3m, "invert"), [0m, 0m, 130m, 6.0m], new Extras(Allergens: "sulphites")),
        R("LIQUEUR_WHISKY", "Whisky|Whisky|Whisky|Whisky", "LIQUEUR", [0m, 700m, 0m, 0m, 0m, 0m], (0m, "none"), [0m, 0m, 230m, 25.0m]),
        R("LIQUEUR_BAILEYS", "Crema di whiskey|Irish cream liqueur|Irischer Cremelikör|Crème de whisky", "LIQUEUR", [25m, 380m, 3.5m, 0m, 3m, 28m], (22m, "sucrose"), [0m, 1m, 330m, 16.0m], new Extras(Allergens: "milk", Flags: "n")),
        R("ROSE_WATER", "Acqua di rose|Rose water|Rosenwasser|Eau de rose", "FLAVOR", [0m, 0m, 0m, 0m, 0m, 0.5m], (0m, "none"), [0m, 0m, 0m, 12.0m]),
        R("ORANGE_BLOSSOM_WATER", "Acqua di fiori d'arancio|Orange blossom water|Orangenblütenwasser|Eau de fleur d'oranger", "FLAVOR", [0m, 0m, 0m, 0m, 0m, 0.5m], (0m, "none"), [0m, 0m, 0m, 12.0m]),
        R("LEMON_ZEST", "Scorza di limone|Lemon zest|Zitronenschale|Zeste de citron", "FLAVOR", [3m, 5m, 0m, 0.3m, 0m, 28m], (3m, "invert"), [10m, 1.5m, 47m, 9.0m]),
        R("WATER", "Acqua|Water|Wasser|Eau", "WATER", [0m, 0m, 0m, 0m, 0m, 0m], (0m, "none"), [0m, 0m, 0m, 0.01m]),
    ];

    private static IEnumerable<GelatoReferenceRow> Fruits()
    {
        (string Code, string Names, decimal Brix, decimal Fresh, decimal Frozen)[] fruits =
        [
            ("STRAWBERRY", "fragola|strawberry|Erdbeere|fraise", 8m, 5.5m, 4.8m),
            ("LEMON", "limone (succo)|lemon (juice)|Zitrone (Saft)|citron (jus)", 8m, 3.2m, 3.0m),
            ("MANGO", "mango|mango|Mango|mangue", 15m, 6.5m, 5.2m),
            ("RASPBERRY", "lampone|raspberry|Himbeere|framboise", 9m, 12.0m, 9.5m),
            ("PASSION_FRUIT", "frutto della passione|passion fruit|Passionsfrucht|fruit de la passion", 15m, 11.0m, 8.5m),
            ("SOUR_CHERRY", "amarena|sour cherry|Sauerkirsche|griotte", 16m, 8.5m, 7.0m),
            ("PEAR", "pera|pear|Birne|poire", 12m, 3.8m, 3.4m),
            ("GREEN_APPLE", "mela verde|green apple|grüner Apfel|pomme verte", 11m, 3.0m, 2.8m),
            ("BANANA", "banana|banana|Banane|banane", 20m, 3.2m, 2.9m),
            ("PEACH", "pesca|peach|Pfirsich|pêche", 11m, 3.5m, 3.0m),
            ("APRICOT", "albicocca|apricot|Aprikose|abricot", 12m, 4.0m, 3.5m),
            ("PINEAPPLE", "ananas|pineapple|Ananas|ananas", 13m, 3.6m, 3.2m),
            ("MELON", "melone|melon|Melone|melon", 9m, 2.8m, 2.6m),
            ("WATERMELON", "anguria|watermelon|Wassermelone|pastèque", 8m, 2.2m, 2.0m),
            ("ORANGE", "arancia|orange|Orange|orange", 11m, 2.5m, 2.3m),
            ("MANDARIN", "mandarino|mandarin|Mandarine|mandarine", 11m, 3.0m, 2.8m),
            ("GRAPEFRUIT", "pompelmo|grapefruit|Grapefruit|pamplemousse", 9m, 3.0m, 2.8m),
            ("KIWI", "kiwi|kiwi|Kiwi|kiwi", 14m, 3.8m, 3.4m),
            ("BLUEBERRY", "mirtillo|blueberry|Heidelbeere|myrtille", 12m, 10.0m, 8.0m),
            ("BLACKBERRY", "mora|blackberry|Brombeere|mûre", 10m, 9.5m, 7.5m),
            ("BLACKCURRANT", "ribes nero|blackcurrant|schwarze Johannisbeere|cassis", 14m, 9.0m, 7.0m),
            ("FIG", "fico|fig|Feige|figue", 18m, 6.0m, 5.2m),
            ("PLUM", "prugna|plum|Pflaume|prune", 14m, 4.0m, 3.5m),
            ("CHERRY", "ciliegia|cherry|Kirsche|cerise", 16m, 7.0m, 6.0m),
            ("POMEGRANATE", "melograno|pomegranate|Granatapfel|grenade", 16m, 7.5m, 6.5m),
            ("LIME", "lime (succo)|lime (juice)|Limette (Saft)|citron vert (jus)", 8m, 4.5m, 4.0m),
            ("PAPAYA", "papaya|papaya|Papaya|papaye", 11m, 5.0m, 4.4m),
            ("LYCHEE", "litchi|lychee|Litschi|litchi", 17m, 7.0m, 6.0m),
            ("GRAPE", "uva|grape|Traube|raisin", 17m, 3.5m, 3.0m),
            ("PERSIMMON", "cachi|persimmon|Kaki|kaki", 18m, 4.5m, 4.0m),
            ("COCONUT_WATER_FRUIT", "cocco (polpa)|coconut (pulp)|Kokos (Fruchtfleisch)|noix de coco (pulpe)", 9m, 5.0m, 4.5m),
            ("PRICKLY_PEAR", "fico d'India|prickly pear|Kaktusfeige|figue de Barbarie", 13m, 6.0m, 5.2m),
            ("BERGAMOT", "bergamotto|bergamot|Bergamotte|bergamote", 9m, 8.0m, 7.0m),
            ("CHESTNUT_FRUIT_PUREE", "castagna (purea)|chestnut (purée)|Marone (Püree)|châtaigne (purée)", 28m, 6.0m, 5.2m),
            ("AVOCADO", "avocado|avocado|Avocado|avocat", 3m, 6.5m, 5.5m),
            ("RHUBARB", "rabarbaro|rhubarb|Rhabarber|rhubarbe", 4m, 3.5m, 3.2m),
            ("QUINCE", "mela cotogna|quince|Quitte|coing", 12m, 4.5m, 4.0m),
            ("CLEMENTINE", "clementina|clementine|Clementine|clémentine", 11m, 3.0m, 2.8m),
            ("REDCURRANT", "ribes rosso|redcurrant|rote Johannisbeere|groseille", 10m, 9.0m, 7.5m),
            ("ELDERFLOWER", "sambuco (sciroppo di fiori)|elderflower (cordial)|Holunderblüte (Sirup)|sureau (sirop de fleurs)", 40m, 7.0m, 6.5m),
            ("MULBERRY", "gelso|mulberry|Maulbeere|mûre blanche", 12m, 9.0m, 7.5m),
            ("TANGERINE_CANDIED_PEEL", "cedro candito|candied citron|kandierte Zitronat|cédrat confit", 55m, 8.0m, 7.5m),
            ("DATE", "dattero (purea)|date (purée)|Dattel (Püree)|datte (purée)", 60m, 6.5m, 6.0m),
            ("PRUNE", "prugna secca (purea)|prune (purée)|Backpflaume (Püree)|pruneau (purée)", 40m, 5.5m, 5.0m),
            ("GUAVA", "guava|guava|Guave|goyave", 10m, 6.0m, 5.2m),
            ("TAMARIND", "tamarindo|tamarind|Tamarinde|tamarin", 35m, 8.0m, 7.0m),
            ("YUZU", "yuzu (succo)|yuzu (juice)|Yuzu (Saft)|yuzu (jus)", 8m, 28.0m, 25.0m),
            ("CUSTARD_APPLE", "annona|custard apple|Rahmapfel|corossol", 20m, 9.0m, 8.0m),
            ("DRAGON_FRUIT", "pitaya|dragon fruit|Drachenfrucht|pitaya", 10m, 8.0m, 7.0m),
        ];

        foreach (var (code, names, brix, fresh, frozen) in fruits)
        {
            var parts = names.Split('|');
            var pod = GelatoMath.Round(brix * 0.95m, 1);
            var pac = GelatoMath.Round(brix * 1.15m, 1);
            var solids = GelatoMath.Round(brix + 2.5m, 1);
            var kcal = GelatoMath.Round((brix * 4m) + 6m, 0);

            yield return R(
                $"FRUIT_{code}",
                $"Purea di {parts[0]} fresca|Fresh {parts[1]} purée|Frisches {parts[2]}-Püree|Purée de {parts[3]} fraîche",
                "FRUIT",
                [pod, pac, 0m, 0.2m, 0m, solids],
                (brix, "invert"),
                [1.8m, 0.8m, kcal, fresh],
                new Extras(Brix: brix));

            yield return R(
                $"FRUIT_{code}_FRZ",
                $"Purea di {parts[0]} surgelata|Frozen {parts[1]} purée|Tiefgekühltes {parts[2]}-Püree|Purée de {parts[3]} surgelée",
                "FRUIT",
                [pod, pac, 0m, 0.2m, 0m, solids],
                (brix, "invert"),
                [1.8m, 0.8m, kcal, frozen],
                new Extras(Flags: "f", Brix: brix));
        }
    }

    private sealed record Extras(
        string? Allergens = null,
        string? Flags = null,
        decimal? Brix = null,
        decimal? CocoaButter = null,
        decimal? CocoaMass = null);
}
