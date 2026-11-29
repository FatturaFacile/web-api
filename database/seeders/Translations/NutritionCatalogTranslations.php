<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Catalogue texts of the nutrition practice vertical (Mod 270): the label of every enumeration value (NUTRITION.V.<ENUM>.<value>), the tariff 590
 * services (NUTRITION.TARIFF.<label>), the physical activity levels (NUTRITION.PAL.<level>), the skinfold sites (NUTRITION.SKINFOLD.<site>), the weekdays
 * (NUTRITION.DAY.<1..7>), the patient report headings (NUTRITION.REPORT.<key>) and the API messages and error texts (NUTRITION.MSG.<code>,
 * NUTRITION.ERR.<code>, taken from lang/{locale}/nutrition_practice.php). Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the
 * German text de-CH and the French text fr-CH. Legal and clinical acronyms (ENPAB, ENPAM, Sistema TS, BIA, BMI, BMR, TDEE, ZSR, GLN, TBW, ECW, ICW) stay
 * untranslated. Placeholders are written {name}. The interface texts of the screens are in NutritionUiFrontendTranslations.
 */
final class NutritionCatalogTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(self::values(), self::physiology(), self::codes(), self::report(), NutritionFoodData::translations());
    }

    /**
     * @return array<string, string>
     */
    public static function all(string $locale): array
    {
        $index = match ($locale) {
            'it' => 0,
            'en' => 1,
            'de' => 2,
            'fr' => 3,
            default => throw new InvalidArgumentException("Unsupported locale [{$locale}]."),
        };

        $resolved = [];

        foreach (self::definitions() as $key => $tuple) {
            $resolved[$key] = $tuple[$index];
        }

        foreach (['messages' => 'NUTRITION.MSG.', 'errors' => 'NUTRITION.ERR.'] as $group => $prefix) {
            /** @var array<string, array<string, string>> $lang */
            $lang = require dirname(__DIR__, 3).'/lang/'.$locale.'/nutrition_practice.php';

            foreach ($lang[$group] as $code => $text) {
                // The API texts use :name placeholders, the clients {name}.
                $resolved[$prefix.$code] = (string) preg_replace('/:([a-z_]+)/', '{$1}', $text);
            }
        }

        return $resolved;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function values(): array
    {
        return [
            'NUTRITION.V.PRACTITIONER_CATEGORY.biologist_nutritionist' => ['Biologo nutrizionista', 'Biologist nutritionist', 'Ernährungsbiologe', 'Biologiste nutritionniste'],
            'NUTRITION.V.PRACTITIONER_CATEGORY.dietitian' => ['Dietista', 'Dietitian', 'Ernährungsberater/in', 'Diététicien/ne'],
            'NUTRITION.V.PRACTITIONER_CATEGORY.medical_dietologist' => ['Medico dietologo', 'Medical dietologist', 'Ernährungsmediziner/in', 'Médecin nutritionniste'],
            'NUTRITION.V.BIOLOGICAL_SEX.male' => ['Maschio', 'Male', 'Männlich', 'Masculin'],
            'NUTRITION.V.BIOLOGICAL_SEX.female' => ['Femmina', 'Female', 'Weiblich', 'Féminin'],
            'NUTRITION.V.PHYSIOLOGICAL_STATE.standard' => ['Standard', 'Standard', 'Standard', 'Standard'],
            'NUTRITION.V.PHYSIOLOGICAL_STATE.pregnancy_trimester_1' => ['Gravidanza, 1° trimestre', 'Pregnancy, 1st trimester', 'Schwangerschaft, 1. Trimester', 'Grossesse, 1er trimestre'],
            'NUTRITION.V.PHYSIOLOGICAL_STATE.pregnancy_trimester_2' => ['Gravidanza, 2° trimestre', 'Pregnancy, 2nd trimester', 'Schwangerschaft, 2. Trimester', 'Grossesse, 2e trimestre'],
            'NUTRITION.V.PHYSIOLOGICAL_STATE.pregnancy_trimester_3' => ['Gravidanza, 3° trimestre', 'Pregnancy, 3rd trimester', 'Schwangerschaft, 3. Trimester', 'Grossesse, 3e trimestre'],
            'NUTRITION.V.PHYSIOLOGICAL_STATE.lactation' => ['Allattamento', 'Lactation', 'Stillzeit', 'Allaitement'],
            'NUTRITION.V.PHYSIOLOGICAL_STATE.athlete' => ['Atleta', 'Athlete', 'Sportler/in', 'Athlète'],
            'NUTRITION.V.RECORD_STATUS.active' => ['Attiva', 'Active', 'Aktiv', 'Active'],
            'NUTRITION.V.RECORD_STATUS.paused' => ['In pausa', 'Paused', 'Pausiert', 'En pause'],
            'NUTRITION.V.RECORD_STATUS.discharged' => ['Percorso concluso', 'Discharged', 'Abgeschlossen', 'Suivi terminé'],
            'NUTRITION.V.RECORD_STATUS.archived' => ['Archiviata', 'Archived', 'Archiviert', 'Archivé'],
            'NUTRITION.V.VISIT_TYPE.initial' => ['Prima visita', 'Initial visit', 'Erstbesuch', 'Première consultation'],
            'NUTRITION.V.VISIT_TYPE.follow_up' => ['Controllo', 'Follow-up', 'Kontrolle', 'Suivi'],
            'NUTRITION.V.MEAL_SLOT.breakfast' => ['Colazione', 'Breakfast', 'Frühstück', 'Petit-déjeuner'],
            'NUTRITION.V.MEAL_SLOT.morning_snack' => ['Spuntino del mattino', 'Morning snack', 'Znüni', 'Collation du matin'],
            'NUTRITION.V.MEAL_SLOT.lunch' => ['Pranzo', 'Lunch', 'Mittagessen', 'Déjeuner'],
            'NUTRITION.V.MEAL_SLOT.afternoon_snack' => ['Merenda', 'Afternoon snack', 'Zvieri', 'Goûter'],
            'NUTRITION.V.MEAL_SLOT.dinner' => ['Cena', 'Dinner', 'Abendessen', 'Dîner'],
            'NUTRITION.V.MEAL_SLOT.pre_workout' => ['Pre-allenamento', 'Pre-workout', 'Vor dem Training', 'Avant l’entraînement'],
            'NUTRITION.V.MEAL_SLOT.post_workout' => ['Post-allenamento', 'Post-workout', 'Nach dem Training', 'Après l’entraînement'],
            'NUTRITION.V.MEAL_SLOT.evening_snack' => ['Spuntino serale', 'Evening snack', 'Abendsnack', 'Collation du soir'],
            'NUTRITION.V.PLAN_STATUS.draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'NUTRITION.V.PLAN_STATUS.published' => ['Pubblicato', 'Published', 'Veröffentlicht', 'Publié'],
            'NUTRITION.V.PLAN_STATUS.archived' => ['Archiviato', 'Archived', 'Archiviert', 'Archivé'],
            'NUTRITION.V.ADHERENCE_STATUS.followed' => ['Seguito', 'Followed', 'Eingehalten', 'Suivi'],
            'NUTRITION.V.ADHERENCE_STATUS.substituted' => ['Sostituito', 'Substituted', 'Ersetzt', 'Substitué'],
            'NUTRITION.V.ADHERENCE_STATUS.off_plan' => ['Fuori piano', 'Off plan', 'Ausserhalb des Plans', 'Hors plan'],
            'NUTRITION.V.ADHERENCE_STATUS.skipped' => ['Saltato', 'Skipped', 'Ausgelassen', 'Sauté'],
            'NUTRITION.V.REMINDER_CHANNEL.whatsapp' => ['WhatsApp', 'WhatsApp', 'WhatsApp', 'WhatsApp'],
            'NUTRITION.V.REMINDER_CHANNEL.email' => ['E-mail', 'E-mail', 'E-Mail', 'E-mail'],
            'NUTRITION.V.REMINDER_CHANNEL.both' => ['WhatsApp ed e-mail', 'WhatsApp and e-mail', 'WhatsApp und E-Mail', 'WhatsApp et e-mail'],
            'NUTRITION.V.PACKAGE_STATUS.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'NUTRITION.V.PACKAGE_STATUS.completed' => ['Completato', 'Completed', 'Abgeschlossen', 'Terminé'],
            'NUTRITION.V.PACKAGE_STATUS.expired' => ['Scaduto', 'Expired', 'Abgelaufen', 'Expiré'],
            'NUTRITION.V.PACKAGE_STATUS.cancelled' => ['Annullato', 'Cancelled', 'Storniert', 'Annulé'],
            'NUTRITION.V.FOOD_CATEGORY.produce' => ['Frutta e verdura', 'Produce', 'Früchte und Gemüse', 'Fruits et légumes'],
            'NUTRITION.V.FOOD_CATEGORY.protein_meat_fish' => ['Carne, pesce e proteine', 'Meat, fish and protein', 'Fleisch, Fisch und Proteine', 'Viande, poisson et protéines'],
            'NUTRITION.V.FOOD_CATEGORY.dairy_eggs' => ['Latticini e uova', 'Dairy and eggs', 'Milchprodukte und Eier', 'Produits laitiers et œufs'],
            'NUTRITION.V.FOOD_CATEGORY.grains_legumes' => ['Cereali e legumi', 'Grains and legumes', 'Getreide und Hülsenfrüchte', 'Céréales et légumineuses'],
            'NUTRITION.V.FOOD_CATEGORY.fats_oils' => ['Grassi e oli', 'Fats and oils', 'Fette und Öle', 'Matières grasses et huiles'],
            'NUTRITION.V.FOOD_CATEGORY.beverages_other' => ['Bevande e altro', 'Beverages and other', 'Getränke und Übriges', 'Boissons et divers'],
            'NUTRITION.V.JURISDICTION.IT' => ['Italia (ENPAB / ENPAM, Sistema TS)', 'Italy (ENPAB / ENPAM, Sistema TS)', 'Italien (ENPAB / ENPAM, Sistema TS)', 'Italie (ENPAB / ENPAM, Sistema TS)'],
            'NUTRITION.V.JURISDICTION.CH' => ['Svizzera (Tariffario 590)', 'Switzerland (Tariff 590)', 'Schweiz (Tarif 590)', 'Suisse (Tarif 590)'],
            'NUTRITION.V.SERVICE_KIND.healthcare' => ['Prestazione sanitaria (esente IVA)', 'Healthcare service (VAT exempt)', 'Gesundheitsleistung (mehrwertsteuerfrei)', 'Prestation de santé (exonérée de TVA)'],
            'NUTRITION.V.SERVICE_KIND.wellness' => ['Benessere e coaching (IVA ordinaria)', 'Wellness and coaching (standard VAT)', 'Wellness und Coaching (Normalsatz)', 'Bien-être et coaching (TVA normale)'],
            'NUTRITION.V.TRANSMISSION_STATUS.not_applicable' => ['Non applicabile', 'Not applicable', 'Nicht anwendbar', 'Non applicable'],
            'NUTRITION.V.TRANSMISSION_STATUS.pending' => ['Da trasmettere', 'Pending', 'Ausstehend', 'À transmettre'],
            'NUTRITION.V.TRANSMISSION_STATUS.opposed' => ['Opposizione del paziente', 'Patient opposition', 'Widerspruch des Patienten', 'Opposition du patient'],
            'NUTRITION.V.TRANSMISSION_STATUS.transmitted' => ['Trasmesso', 'Transmitted', 'Übermittelt', 'Transmis'],
            'NUTRITION.V.TRANSMISSION_STATUS.rejected' => ['Scartato', 'Rejected', 'Abgelehnt', 'Rejeté'],
            'NUTRITION.V.BMI_CLASS.underweight' => ['Sottopeso', 'Underweight', 'Untergewicht', 'Insuffisance pondérale'],
            'NUTRITION.V.BMI_CLASS.normal' => ['Normopeso', 'Normal weight', 'Normalgewicht', 'Poids normal'],
            'NUTRITION.V.BMI_CLASS.overweight' => ['Sovrappeso', 'Overweight', 'Übergewicht', 'Surpoids'],
            'NUTRITION.V.BMI_CLASS.obese_i' => ['Obesità di I grado', 'Obesity class I', 'Adipositas Grad I', 'Obésité de classe I'],
            'NUTRITION.V.BMI_CLASS.obese_ii' => ['Obesità di II grado', 'Obesity class II', 'Adipositas Grad II', 'Obésité de classe II'],
            'NUTRITION.V.BMI_CLASS.obese_iii' => ['Obesità di III grado', 'Obesity class III', 'Adipositas Grad III', 'Obésité de classe III'],
            'NUTRITION.V.RISK_LEVEL.low' => ['Rischio basso', 'Low risk', 'Geringes Risiko', 'Risque faible'],
            'NUTRITION.V.RISK_LEVEL.moderate' => ['Rischio moderato', 'Moderate risk', 'Mittleres Risiko', 'Risque modéré'],
            'NUTRITION.V.RISK_LEVEL.high' => ['Rischio elevato', 'High risk', 'Hohes Risiko', 'Risque élevé'],
            'NUTRITION.V.HYDRATION_STATUS.low' => ['ECW/TBW basso', 'Low ECW/TBW', 'Tiefes ECW/TBW', 'ECW/TBW bas'],
            'NUTRITION.V.HYDRATION_STATUS.balanced' => ['Equilibrio idrico', 'Balanced hydration', 'Ausgeglichener Wasserhaushalt', 'Équilibre hydrique'],
            'NUTRITION.V.HYDRATION_STATUS.borderline' => ['Ritenzione ai limiti', 'Borderline fluid excess', 'Grenzwertige Flüssigkeitseinlagerung', 'Rétention limite'],
            'NUTRITION.V.HYDRATION_STATUS.excess' => ['Ritenzione idrica', 'Fluid excess', 'Flüssigkeitseinlagerung', 'Rétention hydrique'],
            'NUTRITION.V.DOC_KIND.quote' => ['Preventivo', 'Quote', 'Offerte', 'Devis'],
            'NUTRITION.V.DOC_KIND.invoice' => ['Fattura', 'Invoice', 'Rechnung', 'Facture'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function physiology(): array
    {
        return [
            'NUTRITION.PAL.sedentary' => ['Sedentario (1,20)', 'Sedentary (1.20)', 'Sitzend (1,20)', 'Sédentaire (1,20)'],
            'NUTRITION.PAL.light' => ['Leggermente attivo (1,375)', 'Lightly active (1.375)', 'Leicht aktiv (1,375)', 'Légèrement actif (1,375)'],
            'NUTRITION.PAL.moderate' => ['Moderatamente attivo (1,55)', 'Moderately active (1.55)', 'Mässig aktiv (1,55)', 'Modérément actif (1,55)'],
            'NUTRITION.PAL.active' => ['Molto attivo (1,725)', 'Very active (1.725)', 'Sehr aktiv (1,725)', 'Très actif (1,725)'],
            'NUTRITION.PAL.very_active' => ['Estremamente attivo (1,90)', 'Extremely active (1.90)', 'Extrem aktiv (1,90)', 'Extrêmement actif (1,90)'],
            'NUTRITION.SKINFOLD.triceps' => ['Tricipitale', 'Triceps', 'Trizeps', 'Tricipital'],
            'NUTRITION.SKINFOLD.biceps' => ['Bicipitale', 'Biceps', 'Bizeps', 'Bicipital'],
            'NUTRITION.SKINFOLD.subscapular' => ['Sottoscapolare', 'Subscapular', 'Subskapular', 'Sous-scapulaire'],
            'NUTRITION.SKINFOLD.suprailiac' => ['Sovrailiaca', 'Suprailiac', 'Suprailiakal', 'Supra-iliaque'],
            'NUTRITION.SKINFOLD.abdominal' => ['Addominale', 'Abdominal', 'Abdominal', 'Abdominal'],
            'NUTRITION.SKINFOLD.thigh' => ['Coscia', 'Thigh', 'Oberschenkel', 'Cuisse'],
            'NUTRITION.SKINFOLD.calf' => ['Polpaccio', 'Calf', 'Wade', 'Mollet'],
            'NUTRITION.SKINFOLD.chest' => ['Pettorale', 'Chest', 'Brust', 'Pectoral'],
            'NUTRITION.SKINFOLD.midaxillary' => ['Ascellare media', 'Midaxillary', 'Mittlere Axillarlinie', 'Axillaire moyen'],
            'NUTRITION.DAY.1' => ['Lunedì', 'Monday', 'Montag', 'Lundi'],
            'NUTRITION.DAY.2' => ['Martedì', 'Tuesday', 'Dienstag', 'Mardi'],
            'NUTRITION.DAY.3' => ['Mercoledì', 'Wednesday', 'Mittwoch', 'Mercredi'],
            'NUTRITION.DAY.4' => ['Giovedì', 'Thursday', 'Donnerstag', 'Jeudi'],
            'NUTRITION.DAY.5' => ['Venerdì', 'Friday', 'Freitag', 'Vendredi'],
            'NUTRITION.DAY.6' => ['Sabato', 'Saturday', 'Samstag', 'Samedi'],
            'NUTRITION.DAY.7' => ['Domenica', 'Sunday', 'Sonntag', 'Dimanche'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function codes(): array
    {
        return [
            'NUTRITION.TARIFF.initial_consultation' => ['Prima consulenza nutrizionale', 'Initial nutritional consultation', 'Erste Ernährungsberatung', 'Première consultation nutritionnelle'],
            'NUTRITION.TARIFF.follow_up_consultation' => ['Consulenza nutrizionale di controllo', 'Follow-up nutritional consultation', 'Ernährungsberatung zur Kontrolle', 'Consultation nutritionnelle de suivi'],
            'NUTRITION.TARIFF.bia_measurement' => ['Misurazione con bioimpedenziometria', 'Bioelectrical impedance measurement', 'Messung mittels bioelektrischer Impedanzanalyse', 'Mesure par impédancemétrie bioélectrique'],
            'NUTRITION.TARIFF.diet_plan' => ['Elaborazione del piano alimentare', 'Elaboration of the dietary plan', 'Erstellung des Ernährungsplans', 'Élaboration du plan alimentaire'],
        ];
    }

    /**
     * Headings and labels of the patient PDF report.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function report(): array
    {
        return [
            'NUTRITION.REPORT.TITLE' => ['Relazione nutrizionale', 'Nutrition report', 'Ernährungsbericht', 'Rapport nutritionnel'],
            'NUTRITION.REPORT.SUMMARY' => ['Riepilogo del paziente', 'Patient summary', 'Patientenübersicht', 'Résumé du patient'],
            'NUTRITION.REPORT.PATIENT' => ['Paziente', 'Patient', 'Patient/in', 'Patient'],
            'NUTRITION.REPORT.CODE' => ['Codice cartella', 'Record code', 'Aktencode', 'Code du dossier'],
            'NUTRITION.REPORT.BIRTH_DATE' => ['Data di nascita', 'Date of birth', 'Geburtsdatum', 'Date de naissance'],
            'NUTRITION.REPORT.SEX' => ['Sesso', 'Sex', 'Geschlecht', 'Sexe'],
            'NUTRITION.REPORT.HEIGHT' => ['Altezza (cm)', 'Height (cm)', 'Grösse (cm)', 'Taille (cm)'],
            'NUTRITION.REPORT.CATEGORY' => ['Professionista', 'Practitioner', 'Fachperson', 'Praticien'],
            'NUTRITION.REPORT.LAST_VISIT' => ['Ultima visita', 'Latest visit', 'Letzter Besuch', 'Dernière consultation'],
            'NUTRITION.REPORT.VISIT_COMPARISON' => ['Confronto con la visita precedente', 'Comparison with the previous visit', 'Vergleich mit dem vorherigen Besuch', 'Comparaison avec la consultation précédente'],
            'NUTRITION.REPORT.METRIC' => ['Parametro', 'Parameter', 'Parameter', 'Paramètre'],
            'NUTRITION.REPORT.CURRENT' => ['Attuale', 'Current', 'Aktuell', 'Actuel'],
            'NUTRITION.REPORT.PREVIOUS' => ['Precedente', 'Previous', 'Vorher', 'Précédent'],
            'NUTRITION.REPORT.DELTA' => ['Variazione', 'Change', 'Veränderung', 'Variation'],
            'NUTRITION.REPORT.WEIGHT' => ['Peso (kg)', 'Weight (kg)', 'Gewicht (kg)', 'Poids (kg)'],
            'NUTRITION.REPORT.BMI' => ['BMI', 'BMI', 'BMI', 'IMC'],
            'NUTRITION.REPORT.WAIST' => ['Vita (cm)', 'Waist (cm)', 'Taille (Umfang, cm)', 'Tour de taille (cm)'],
            'NUTRITION.REPORT.HIP' => ['Fianchi (cm)', 'Hip (cm)', 'Hüfte (cm)', 'Hanches (cm)'],
            'NUTRITION.REPORT.WHR' => ['Rapporto vita/fianchi', 'Waist-to-hip ratio', 'Taille-Hüft-Verhältnis', 'Rapport taille/hanches'],
            'NUTRITION.REPORT.FAT_MASS_PCT' => ['Massa grassa (%)', 'Fat mass (%)', 'Fettmasse (%)', 'Masse grasse (%)'],
            'NUTRITION.REPORT.FAT_MASS' => ['Massa grassa (kg)', 'Fat mass (kg)', 'Fettmasse (kg)', 'Masse grasse (kg)'],
            'NUTRITION.REPORT.FAT_FREE_MASS' => ['Massa magra (kg)', 'Fat free mass (kg)', 'Fettfreie Masse (kg)', 'Masse maigre (kg)'],
            'NUTRITION.REPORT.TBW' => ['Acqua totale TBW (l)', 'Total body water TBW (l)', 'Gesamtkörperwasser TBW (l)', 'Eau corporelle totale TBW (l)'],
            'NUTRITION.REPORT.ECW' => ['Acqua extracellulare ECW (l)', 'Extracellular water ECW (l)', 'Extrazelluläres Wasser ECW (l)', 'Eau extracellulaire ECW (l)'],
            'NUTRITION.REPORT.ICW' => ['Acqua intracellulare ICW (l)', 'Intracellular water ICW (l)', 'Intrazelluläres Wasser ICW (l)', 'Eau intracellulaire ICW (l)'],
            'NUTRITION.REPORT.ECW_TBW' => ['Rapporto ECW/TBW', 'ECW/TBW ratio', 'ECW/TBW-Verhältnis', 'Rapport ECW/TBW'],
            'NUTRITION.REPORT.PHASE_ANGLE' => ['Angolo di fase (°)', 'Phase angle (°)', 'Phasenwinkel (°)', 'Angle de phase (°)'],
            'NUTRITION.REPORT.BMR_MIFFLIN' => ['Metabolismo basale, Mifflin-St Jeor (kcal)', 'Resting metabolic rate, Mifflin-St Jeor (kcal)', 'Grundumsatz, Mifflin-St Jeor (kcal)', 'Métabolisme de base, Mifflin-St Jeor (kcal)'],
            'NUTRITION.REPORT.BMR_KATCH' => ['Metabolismo basale, Katch-McArdle (kcal)', 'Resting metabolic rate, Katch-McArdle (kcal)', 'Grundumsatz, Katch-McArdle (kcal)', 'Métabolisme de base, Katch-McArdle (kcal)'],
            'NUTRITION.REPORT.TDEE' => ['Fabbisogno energetico giornaliero TDEE (kcal)', 'Total daily energy expenditure TDEE (kcal)', 'Täglicher Gesamtenergiebedarf TDEE (kcal)', 'Dépense énergétique quotidienne TDEE (kcal)'],
            'NUTRITION.REPORT.TRENDS' => ['Andamento nel tempo', 'Trends over time', 'Verlauf', 'Évolution dans le temps'],
            'NUTRITION.REPORT.CHART_WEIGHT_BMI' => ['Peso e BMI', 'Weight and BMI', 'Gewicht und BMI', 'Poids et IMC'],
            'NUTRITION.REPORT.CHART_COMPOSITION' => ['Composizione corporea', 'Body composition', 'Körperzusammensetzung', 'Composition corporelle'],
            'NUTRITION.REPORT.CHART_HYDRATION' => ['Idratazione', 'Hydration', 'Hydratation', 'Hydratation'],
            'NUTRITION.REPORT.CHART_PHASE_ANGLE' => ['Angolo di fase', 'Phase angle', 'Phasenwinkel', 'Angle de phase'],
            'NUTRITION.REPORT.RECOMMENDATIONS' => ['Indicazioni del professionista', 'Practitioner recommendations', 'Empfehlungen der Fachperson', 'Recommandations du praticien'],
            'NUTRITION.REPORT.NO_RECOMMENDATIONS' => ['Nessuna indicazione registrata.', 'No recommendations recorded.', 'Keine Empfehlungen erfasst.', 'Aucune recommandation enregistrée.'],
            'NUTRITION.REPORT.MEAL_PLAN' => ['Piano alimentare settimanale', 'Weekly meal plan', 'Wöchentlicher Ernährungsplan', 'Plan alimentaire hebdomadaire'],
            'NUTRITION.REPORT.KCAL' => ['kcal', 'kcal', 'kcal', 'kcal'],
            'NUTRITION.REPORT.PROTEINS' => ['Proteine (g)', 'Protein (g)', 'Eiweiss (g)', 'Protéines (g)'],
            'NUTRITION.REPORT.CARBS' => ['Carboidrati (g)', 'Carbohydrates (g)', 'Kohlenhydrate (g)', 'Glucides (g)'],
            'NUTRITION.REPORT.FATS' => ['Grassi (g)', 'Fats (g)', 'Fette (g)', 'Lipides (g)'],
            'NUTRITION.REPORT.FIBER' => ['Fibre (g)', 'Fiber (g)', 'Ballaststoffe (g)', 'Fibres (g)'],
            'NUTRITION.REPORT.DAILY_AVERAGE' => ['Media giornaliera', 'Daily average', 'Tagesdurchschnitt', 'Moyenne quotidienne'],
            'NUTRITION.REPORT.TARGET' => ['Obiettivo giornaliero (kcal)', 'Daily target (kcal)', 'Tagesziel (kcal)', 'Objectif quotidien (kcal)'],
            'NUTRITION.REPORT.SLOT' => ['Pasto', 'Meal', 'Mahlzeit', 'Repas'],
            'NUTRITION.REPORT.FOOD' => ['Alimento', 'Food', 'Lebensmittel', 'Aliment'],
            'NUTRITION.REPORT.GRAMS' => ['Quantità (g)', 'Quantity (g)', 'Menge (g)', 'Quantité (g)'],
            'NUTRITION.REPORT.UNITS' => ['Confezioni o pezzi', 'Packs or pieces', 'Packungen oder Stück', 'Paquets ou pièces'],
            'NUTRITION.REPORT.SHOPPING_LIST' => ['Lista della spesa settimanale', 'Weekly shopping list', 'Wöchentliche Einkaufsliste', 'Liste de courses hebdomadaire'],
            'NUTRITION.REPORT.NO_DATA' => ['Nessun dato disponibile.', 'No data available.', 'Keine Daten verfügbar.', 'Aucune donnée disponible.'],
            'NUTRITION.REPORT.GENERATED' => ['Generato il', 'Generated on', 'Erstellt am', 'Généré le'],
            'NUTRITION.REPORT.CONFIDENTIAL' => ['Documento riservato: contiene dati sanitari personali.', 'Confidential document: it contains personal health data.', 'Vertrauliches Dokument: enthält persönliche Gesundheitsdaten.', 'Document confidentiel : il contient des données de santé personnelles.'],
        ];
    }
}
