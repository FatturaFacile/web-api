<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

/**
 * GHS pictograms, CLP hazard statements (H) and precautionary statements (P) in it / en / de / fr, keyed ADR.GHS.<code>, ADR.H.<code> and ADR.P.<code>. The
 * texts follow the wording of the CLP regulation (EC 1272/2008) annexes III and IV; a combined statement keeps its "+" in the code (P301+P310).
 * Each entry is [it, en, de, fr].
 */
final class AdrHazardPhraseData
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        $entries = [];

        foreach (self::pictograms() as $code => $tuple) {
            $entries['ADR.GHS.'.$code] = $tuple;
        }

        foreach (self::hazardStatements() as $code => $tuple) {
            $entries['ADR.H.'.$code] = $tuple;
        }

        foreach (self::precautionaryStatements() as $code => $tuple) {
            $entries['ADR.P.'.$code] = $tuple;
        }

        return $entries;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function pictograms(): array
    {
        return [
            'GHS01' => ['Esplosivo', 'Exploding bomb', 'Explodierende Bombe', 'Bombe explosant'],
            'GHS02' => ['Infiammabile', 'Flame', 'Flamme', 'Flamme'],
            'GHS03' => ['Comburente', 'Flame over circle', 'Flamme über einem Kreis', 'Flamme sur un cercle'],
            'GHS04' => ['Gas sotto pressione', 'Gas cylinder', 'Gasflasche', 'Bouteille de gaz'],
            'GHS05' => ['Corrosivo', 'Corrosion', 'Ätzwirkung', 'Corrosion'],
            'GHS06' => ['Tossicità acuta', 'Skull and crossbones', 'Totenkopf mit gekreuzten Knochen', 'Tête de mort sur deux tibias'],
            'GHS07' => ['Pericolo per la salute (irritante)', 'Exclamation mark', 'Ausrufezeichen', 'Point d’exclamation'],
            'GHS08' => ['Pericolo grave per la salute', 'Health hazard', 'Gesundheitsgefahr', 'Danger pour la santé'],
            'GHS09' => ['Pericoloso per l’ambiente', 'Environment', 'Umwelt', 'Environnement'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function hazardStatements(): array
    {
        return [
            'H200' => ['Esplosivo instabile.', 'Unstable explosive.', 'Instabil, explosiv.', 'Explosif instable.'],
            'H201' => ['Esplosivo; pericolo di esplosione di massa.', 'Explosive; mass explosion hazard.', 'Explosiv, Gefahr der Massenexplosion.', 'Explosif; danger d’explosion en masse.'],
            'H202' => ['Esplosivo; grave pericolo di proiezione.', 'Explosive; severe projection hazard.', 'Explosiv, große Gefahr durch Splitter, Spreng- und Wurfstücke.', 'Explosif; danger sérieux de projection.'],
            'H203' => ['Esplosivo; pericolo di incendio, di spostamento d’aria o di proiezione.', 'Explosive; fire, blast or projection hazard.', 'Explosiv; Gefahr durch Feuer, Luftdruck oder Splitter, Spreng- und Wurfstücke.', 'Explosif; danger d’incendie, d’effet de souffle ou de projection.'],
            'H204' => ['Pericolo d’incendio o di proiezione.', 'Fire or projection hazard.', 'Gefahr durch Feuer oder Splitter, Spreng- und Wurfstücke.', 'Danger d’incendie ou de projection.'],
            'H220' => ['Gas altamente infiammabile.', 'Extremely flammable gas.', 'Extrem entzündbares Gas.', 'Gaz extrêmement inflammable.'],
            'H221' => ['Gas infiammabile.', 'Flammable gas.', 'Entzündbares Gas.', 'Gaz inflammable.'],
            'H222' => ['Aerosol altamente infiammabile.', 'Extremely flammable aerosol.', 'Extrem entzündbares Aerosol.', 'Aérosol extrêmement inflammable.'],
            'H223' => ['Aerosol infiammabile.', 'Flammable aerosol.', 'Entzündbares Aerosol.', 'Aérosol inflammable.'],
            'H224' => ['Liquido e vapori altamente infiammabili.', 'Extremely flammable liquid and vapour.', 'Flüssigkeit und Dampf extrem entzündbar.', 'Liquide et vapeurs extrêmement inflammables.'],
            'H225' => ['Liquido e vapori facilmente infiammabili.', 'Highly flammable liquid and vapour.', 'Flüssigkeit und Dampf leicht entzündbar.', 'Liquide et vapeurs très inflammables.'],
            'H226' => ['Liquido e vapori infiammabili.', 'Flammable liquid and vapour.', 'Flüssigkeit und Dampf entzündbar.', 'Liquide et vapeurs inflammables.'],
            'H228' => ['Solido infiammabile.', 'Flammable solid.', 'Entzündbarer Feststoff.', 'Matière solide inflammable.'],
            'H229' => ['Contenitore pressurizzato: può scoppiare se riscaldato.', 'Pressurised container: may burst if heated.', 'Behälter steht unter Druck: Kann bei Erwärmung bersten.', 'Récipient sous pression: peut éclater sous l’effet de la chaleur.'],
            'H240' => ['Rischio di esplosione per riscaldamento.', 'Heating may cause an explosion.', 'Erwärmung kann Explosion verursachen.', 'Peut exploser sous l’effet de la chaleur.'],
            'H241' => ['Rischio di incendio o di esplosione per riscaldamento.', 'Heating may cause a fire or explosion.', 'Erwärmung kann Brand oder Explosion verursachen.', 'Peut s’enflammer ou exploser sous l’effet de la chaleur.'],
            'H242' => ['Rischio di incendio per riscaldamento.', 'Heating may cause a fire.', 'Erwärmung kann Brand verursachen.', 'Peut s’enflammer sous l’effet de la chaleur.'],
            'H250' => ['Spontaneamente infiammabile all’aria.', 'Catches fire spontaneously if exposed to air.', 'Entzündet sich in Berührung mit Luft von selbst.', 'S’enflamme spontanément au contact de l’air.'],
            'H251' => ['Autoriscaldante; può infiammarsi.', 'Self-heating; may catch fire.', 'Selbsterhitzungsfähig; kann in Brand geraten.', 'Matière auto-échauffante; peut s’enflammer.'],
            'H252' => ['Autoriscaldante in grandi quantità; può infiammarsi.', 'Self-heating in large quantities; may catch fire.', 'In großen Mengen selbsterhitzungsfähig; kann in Brand geraten.', 'Matière auto-échauffante en grandes quantités; peut s’enflammer.'],
            'H260' => ['A contatto con l’acqua libera gas infiammabili che possono infiammarsi spontaneamente.', 'In contact with water releases flammable gases which may ignite spontaneously.', 'Entwickelt in Berührung mit Wasser entzündbare Gase, die sich spontan entzünden können.', 'Dégage, au contact de l’eau, des gaz inflammables qui peuvent s’enflammer spontanément.'],
            'H261' => ['A contatto con l’acqua libera gas infiammabili.', 'In contact with water releases flammable gas.', 'Entwickelt in Berührung mit Wasser entzündbare Gase.', 'Dégage, au contact de l’eau, des gaz inflammables.'],
            'H270' => ['Può provocare o aggravare un incendio; comburente.', 'May cause or intensify fire; oxidiser.', 'Kann Brand verursachen oder verstärken; Oxidationsmittel.', 'Peut provoquer ou aggraver un incendie; comburant.'],
            'H271' => ['Può provocare un incendio o un’esplosione; molto comburente.', 'May cause fire or explosion; strong oxidiser.', 'Kann Brand oder Explosion verursachen; starkes Oxidationsmittel.', 'Peut provoquer un incendie ou une explosion; comburant puissant.'],
            'H272' => ['Può aggravare un incendio; comburente.', 'May intensify fire; oxidiser.', 'Kann Brand verstärken; Oxidationsmittel.', 'Peut aggraver un incendie; comburant.'],
            'H280' => ['Contiene gas sotto pressione; può esplodere se riscaldato.', 'Contains gas under pressure; may explode if heated.', 'Enthält Gas unter Druck; kann bei Erwärmung explodieren.', 'Contient un gaz sous pression; peut exploser sous l’effet de la chaleur.'],
            'H281' => ['Contiene gas refrigerato; può provocare ustioni o lesioni criogeniche.', 'Contains refrigerated gas; may cause cryogenic burns or injury.', 'Enthält tiefgekühltes Gas; kann Kälteverbrennungen oder -verletzungen verursachen.', 'Contient un gaz réfrigéré; peut causer des brûlures ou blessures cryogéniques.'],
            'H290' => ['Può essere corrosivo per i metalli.', 'May be corrosive to metals.', 'Kann gegenüber Metallen korrosiv sein.', 'Peut être corrosif pour les métaux.'],
            'H300' => ['Letale se ingerito.', 'Fatal if swallowed.', 'Lebensgefahr bei Verschlucken.', 'Mortel en cas d’ingestion.'],
            'H301' => ['Tossico se ingerito.', 'Toxic if swallowed.', 'Giftig bei Verschlucken.', 'Toxique en cas d’ingestion.'],
            'H302' => ['Nocivo se ingerito.', 'Harmful if swallowed.', 'Gesundheitsschädlich bei Verschlucken.', 'Nocif en cas d’ingestion.'],
            'H304' => ['Può essere letale in caso di ingestione e penetrazione nelle vie respiratorie.', 'May be fatal if swallowed and enters airways.', 'Kann bei Verschlucken und Eindringen in die Atemwege tödlich sein.', 'Peut être mortel en cas d’ingestion et de pénétration dans les voies respiratoires.'],
            'H310' => ['Letale a contatto con la pelle.', 'Fatal in contact with skin.', 'Lebensgefahr bei Hautkontakt.', 'Mortel par contact cutané.'],
            'H311' => ['Tossico a contatto con la pelle.', 'Toxic in contact with skin.', 'Giftig bei Hautkontakt.', 'Toxique par contact cutané.'],
            'H312' => ['Nocivo a contatto con la pelle.', 'Harmful in contact with skin.', 'Gesundheitsschädlich bei Hautkontakt.', 'Nocif par contact cutané.'],
            'H314' => ['Provoca gravi ustioni cutanee e gravi lesioni oculari.', 'Causes severe skin burns and eye damage.', 'Verursacht schwere Verätzungen der Haut und schwere Augenschäden.', 'Provoque des brûlures de la peau et des lésions oculaires graves.'],
            'H315' => ['Provoca irritazione cutanea.', 'Causes skin irritation.', 'Verursacht Hautreizungen.', 'Provoque une irritation cutanée.'],
            'H317' => ['Può provocare una reazione allergica cutanea.', 'May cause an allergic skin reaction.', 'Kann allergische Hautreaktionen verursachen.', 'Peut provoquer une allergie cutanée.'],
            'H318' => ['Provoca gravi lesioni oculari.', 'Causes serious eye damage.', 'Verursacht schwere Augenschäden.', 'Provoque des lésions oculaires graves.'],
            'H319' => ['Provoca grave irritazione oculare.', 'Causes serious eye irritation.', 'Verursacht schwere Augenreizung.', 'Provoque une sévère irritation des yeux.'],
            'H330' => ['Letale se inalato.', 'Fatal if inhaled.', 'Lebensgefahr bei Einatmen.', 'Mortel par inhalation.'],
            'H331' => ['Tossico se inalato.', 'Toxic if inhaled.', 'Giftig bei Einatmen.', 'Toxique par inhalation.'],
            'H332' => ['Nocivo se inalato.', 'Harmful if inhaled.', 'Gesundheitsschädlich bei Einatmen.', 'Nocif par inhalation.'],
            'H334' => ['Può provocare sintomi allergici o asmatici o difficoltà respiratorie se inalato.', 'May cause allergy or asthma symptoms or breathing difficulties if inhaled.', 'Kann bei Einatmen Allergie, asthmaartige Symptome oder Atembeschwerden verursachen.', 'Peut provoquer des symptômes allergiques ou d’asthme ou des difficultés respiratoires par inhalation.'],
            'H335' => ['Può irritare le vie respiratorie.', 'May cause respiratory irritation.', 'Kann die Atemwege reizen.', 'Peut irriter les voies respiratoires.'],
            'H336' => ['Può provocare sonnolenza o vertigini.', 'May cause drowsiness or dizziness.', 'Kann Schläfrigkeit und Benommenheit verursachen.', 'Peut provoquer somnolence ou vertiges.'],
            'H340' => ['Può provocare alterazioni genetiche.', 'May cause genetic defects.', 'Kann genetische Defekte verursachen.', 'Peut induire des anomalies génétiques.'],
            'H341' => ['Sospettato di provocare alterazioni genetiche.', 'Suspected of causing genetic defects.', 'Kann vermutlich genetische Defekte verursachen.', 'Susceptible d’induire des anomalies génétiques.'],
            'H350' => ['Può provocare il cancro.', 'May cause cancer.', 'Kann Krebs erzeugen.', 'Peut provoquer le cancer.'],
            'H351' => ['Sospettato di provocare il cancro.', 'Suspected of causing cancer.', 'Kann vermutlich Krebs erzeugen.', 'Susceptible de provoquer le cancer.'],
            'H360' => ['Può nuocere alla fertilità o al feto.', 'May damage fertility or the unborn child.', 'Kann die Fruchtbarkeit beeinträchtigen oder das Kind im Mutterleib schädigen.', 'Peut nuire à la fertilité ou au fœtus.'],
            'H361' => ['Sospettato di nuocere alla fertilità o al feto.', 'Suspected of damaging fertility or the unborn child.', 'Kann vermutlich die Fruchtbarkeit beeinträchtigen oder das Kind im Mutterleib schädigen.', 'Susceptible de nuire à la fertilité ou au fœtus.'],
            'H362' => ['Può essere nocivo per i lattanti allattati al seno.', 'May cause harm to breast-fed children.', 'Kann Säuglinge über die Muttermilch schädigen.', 'Peut être nocif pour les bébés nourris au lait maternel.'],
            'H370' => ['Provoca danni agli organi.', 'Causes damage to organs.', 'Schädigt die Organe.', 'Risque avéré d’effets graves pour les organes.'],
            'H371' => ['Può provocare danni agli organi.', 'May cause damage to organs.', 'Kann die Organe schädigen.', 'Risque présumé d’effets graves pour les organes.'],
            'H372' => ['Provoca danni agli organi in caso di esposizione prolungata o ripetuta.', 'Causes damage to organs through prolonged or repeated exposure.', 'Schädigt die Organe bei längerer oder wiederholter Exposition.', 'Risque avéré d’effets graves pour les organes à la suite d’expositions répétées ou d’une exposition prolongée.'],
            'H373' => ['Può provocare danni agli organi in caso di esposizione prolungata o ripetuta.', 'May cause damage to organs through prolonged or repeated exposure.', 'Kann die Organe schädigen bei längerer oder wiederholter Exposition.', 'Risque présumé d’effets graves pour les organes à la suite d’expositions répétées ou d’une exposition prolongée.'],
            'H400' => ['Molto tossico per gli organismi acquatici.', 'Very toxic to aquatic life.', 'Sehr giftig für Wasserorganismen.', 'Très toxique pour les organismes aquatiques.'],
            'H410' => ['Molto tossico per gli organismi acquatici con effetti di lunga durata.', 'Very toxic to aquatic life with long lasting effects.', 'Sehr giftig für Wasserorganismen mit langfristiger Wirkung.', 'Très toxique pour les organismes aquatiques, entraîne des effets néfastes à long terme.'],
            'H411' => ['Tossico per gli organismi acquatici con effetti di lunga durata.', 'Toxic to aquatic life with long lasting effects.', 'Giftig für Wasserorganismen, mit langfristiger Wirkung.', 'Toxique pour les organismes aquatiques, entraîne des effets néfastes à long terme.'],
            'H412' => ['Nocivo per gli organismi acquatici con effetti di lunga durata.', 'Harmful to aquatic life with long lasting effects.', 'Schädlich für Wasserorganismen, mit langfristiger Wirkung.', 'Nocif pour les organismes aquatiques, entraîne des effets néfastes à long terme.'],
            'H413' => ['Può essere nocivo per gli organismi acquatici con effetti di lunga durata.', 'May cause long lasting harmful effects to aquatic life.', 'Kann für Wasserorganismen schädlich sein, mit langfristiger Wirkung.', 'Peut être nocif à long terme pour les organismes aquatiques.'],
            'EUH066' => ['L’esposizione ripetuta può provocare secchezza o screpolature della pelle.', 'Repeated exposure may cause skin dryness or cracking.', 'Wiederholter Kontakt kann zu spröder oder rissiger Haut führen.', 'L’exposition répétée peut provoquer dessèchement ou gerçures de la peau.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function precautionaryStatements(): array
    {
        return [
            'P101' => ['In caso di consultazione di un medico, tenere a disposizione il contenitore o l’etichetta del prodotto.', 'If medical advice is needed, have product container or label at hand.', 'Ist ärztlicher Rat erforderlich, Verpackung oder Kennzeichnungsetikett bereithalten.', 'En cas de consultation d’un médecin, garder à disposition le récipient ou l’étiquette.'],
            'P102' => ['Tenere fuori dalla portata dei bambini.', 'Keep out of reach of children.', 'Darf nicht in die Hände von Kindern gelangen.', 'Tenir hors de portée des enfants.'],
            'P103' => ['Leggere l’etichetta prima dell’uso.', 'Read label before use.', 'Vor Gebrauch Kennzeichnungsetikett lesen.', 'Lire l’étiquette avant utilisation.'],
            'P201' => ['Procurarsi istruzioni specifiche prima dell’uso.', 'Obtain special instructions before use.', 'Vor Gebrauch besondere Anweisungen einholen.', 'Se procurer les instructions spéciales avant utilisation.'],
            'P202' => ['Non manipolare prima di avere letto e compreso tutte le avvertenze.', 'Do not handle until all safety precautions have been read and understood.', 'Vor Gebrauch alle Sicherheitshinweise lesen und verstehen.', 'Ne pas manipuler avant d’avoir lu et compris toutes les précautions de sécurité.'],
            'P210' => ['Tenere lontano da fonti di calore, superfici riscaldate, scintille, fiamme libere e altre fonti di accensione. Non fumare.', 'Keep away from heat, hot surfaces, sparks, open flames and other ignition sources. No smoking.', 'Von Hitze, heißen Oberflächen, Funken, offenen Flammen sowie anderen Zündquellen fernhalten. Nicht rauchen.', 'Tenir à l’écart de la chaleur, des surfaces chaudes, des étincelles, des flammes nues et de toute autre source d’inflammation. Ne pas fumer.'],
            'P233' => ['Tenere il recipiente ben chiuso.', 'Keep container tightly closed.', 'Behälter dicht verschlossen halten.', 'Maintenir le récipient fermé de manière étanche.'],
            'P240' => ['Mettere a terra e a massa il contenitore e il dispositivo ricevente.', 'Ground and bond container and receiving equipment.', 'Behälter und zu befüllende Anlage erden.', 'Mise à la terre et liaison équipotentielle du récipient et du matériel de réception.'],
            'P241' => ['Utilizzare impianti elettrici, di ventilazione e di illuminazione a prova di esplosione.', 'Use explosion-proof electrical, ventilating and lighting equipment.', 'Explosionsgeschützte elektrische Betriebsmittel, Lüftungsanlagen und Beleuchtung verwenden.', 'Utiliser du matériel électrique, de ventilation et d’éclairage antidéflagrant.'],
            'P242' => ['Utilizzare solo utensili antiscintillamento.', 'Use non-sparking tools.', 'Nur funkenfreies Werkzeug verwenden.', 'Ne pas utiliser d’outils produisant des étincelles.'],
            'P243' => ['Prendere precauzioni contro le scariche elettrostatiche.', 'Take action to prevent static discharges.', 'Maßnahmen gegen elektrostatische Aufladungen treffen.', 'Prendre des mesures de précaution contre les décharges électrostatiques.'],
            'P260' => ['Non respirare polveri, fumi, gas, nebbie, vapori, aerosol.', 'Do not breathe dust, fume, gas, mist, vapours or spray.', 'Staub, Rauch, Gas, Nebel, Dampf, Aerosol nicht einatmen.', 'Ne pas respirer les poussières, fumées, gaz, brouillards, vapeurs, aérosols.'],
            'P261' => ['Evitare di respirare polveri, fumi, gas, nebbie, vapori, aerosol.', 'Avoid breathing dust, fume, gas, mist, vapours or spray.', 'Einatmen von Staub, Rauch, Gas, Nebel, Dampf, Aerosol vermeiden.', 'Éviter de respirer les poussières, fumées, gaz, brouillards, vapeurs, aérosols.'],
            'P264' => ['Lavare accuratamente le mani dopo l’uso.', 'Wash hands thoroughly after handling.', 'Nach Gebrauch Hände gründlich waschen.', 'Se laver les mains soigneusement après manipulation.'],
            'P270' => ['Non mangiare, né bere, né fumare durante l’uso.', 'Do not eat, drink or smoke when using this product.', 'Bei Gebrauch nicht essen, trinken oder rauchen.', 'Ne pas manger, boire ou fumer en manipulant ce produit.'],
            'P271' => ['Utilizzare soltanto all’aperto o in luogo ben ventilato.', 'Use only outdoors or in a well-ventilated area.', 'Nur im Freien oder in gut belüfteten Räumen verwenden.', 'Utiliser seulement en plein air ou dans un endroit bien ventilé.'],
            'P273' => ['Non disperdere nell’ambiente.', 'Avoid release to the environment.', 'Freisetzung in die Umwelt vermeiden.', 'Éviter le rejet dans l’environnement.'],
            'P280' => ['Indossare guanti, indumenti protettivi, proteggere gli occhi e il viso.', 'Wear protective gloves, protective clothing, eye protection and face protection.', 'Schutzhandschuhe, Schutzkleidung, Augenschutz und Gesichtsschutz tragen.', 'Porter des gants de protection, des vêtements de protection, un équipement de protection des yeux et du visage.'],
            'P301+P310' => ['IN CASO DI INGESTIONE: contattare immediatamente un CENTRO ANTIVELENI o un medico.', 'IF SWALLOWED: Immediately call a POISON CENTER or doctor.', 'BEI VERSCHLUCKEN: Sofort GIFTINFORMATIONSZENTRUM oder Arzt anrufen.', 'EN CAS D’INGESTION: appeler immédiatement un CENTRE ANTIPOISON ou un médecin.'],
            'P301+P312' => ['IN CASO DI INGESTIONE: in caso di malessere, contattare un CENTRO ANTIVELENI o un medico.', 'IF SWALLOWED: Call a POISON CENTER or doctor if you feel unwell.', 'BEI VERSCHLUCKEN: Bei Unwohlsein GIFTINFORMATIONSZENTRUM oder Arzt anrufen.', 'EN CAS D’INGESTION: appeler un CENTRE ANTIPOISON ou un médecin en cas de malaise.'],
            'P301+P330+P331' => ['IN CASO DI INGESTIONE: sciacquare la bocca. NON provocare il vomito.', 'IF SWALLOWED: Rinse mouth. Do NOT induce vomiting.', 'BEI VERSCHLUCKEN: Mund ausspülen. KEIN Erbrechen herbeiführen.', 'EN CAS D’INGESTION: rincer la bouche. NE PAS faire vomir.'],
            'P302+P352' => ['IN CASO DI CONTATTO CON LA PELLE: lavare abbondantemente con acqua.', 'IF ON SKIN: Wash with plenty of water.', 'BEI BERÜHRUNG MIT DER HAUT: Mit viel Wasser waschen.', 'EN CAS DE CONTACT AVEC LA PEAU: laver abondamment à l’eau.'],
            'P303+P361+P353' => ['IN CASO DI CONTATTO CON LA PELLE (o con i capelli): togliere immediatamente tutti gli indumenti contaminati. Sciacquare la pelle con acqua o fare una doccia.', 'IF ON SKIN (or hair): Take off immediately all contaminated clothing. Rinse skin with water or shower.', 'BEI BERÜHRUNG MIT DER HAUT (oder dem Haar): Alle kontaminierten Kleidungsstücke sofort ausziehen. Haut mit Wasser abwaschen oder duschen.', 'EN CAS DE CONTACT AVEC LA PEAU (ou les cheveux): enlever immédiatement les vêtements contaminés. Rincer la peau à l’eau ou se doucher.'],
            'P304+P340' => ['IN CASO DI INALAZIONE: trasportare l’infortunato all’aria aperta e mantenerlo a riposo in posizione che favorisca la respirazione.', 'IF INHALED: Remove person to fresh air and keep comfortable for breathing.', 'BEI EINATMEN: Die Person an die frische Luft bringen und für ungehinderte Atmung sorgen.', 'EN CAS D’INHALATION: transporter la personne à l’extérieur et la maintenir dans une position où elle peut confortablement respirer.'],
            'P305+P351+P338' => ['IN CASO DI CONTATTO CON GLI OCCHI: sciacquare accuratamente per parecchi minuti. Togliere le eventuali lenti a contatto se è agevole farlo. Continuare a sciacquare.', 'IF IN EYES: Rinse cautiously with water for several minutes. Remove contact lenses, if present and easy to do. Continue rinsing.', 'BEI KONTAKT MIT DEN AUGEN: Einige Minuten lang behutsam mit Wasser spülen. Eventuell vorhandene Kontaktlinsen nach Möglichkeit entfernen. Weiter spülen.', 'EN CAS DE CONTACT AVEC LES YEUX: rincer avec précaution à l’eau pendant plusieurs minutes. Enlever les lentilles de contact si la victime en porte et si elles peuvent être facilement enlevées. Continuer à rincer.'],
            'P308+P313' => ['IN CASO di esposizione o di possibile esposizione: consultare un medico.', 'IF exposed or concerned: Get medical advice or attention.', 'BEI Exposition oder falls betroffen: Ärztlichen Rat einholen oder ärztliche Hilfe hinzuziehen.', 'EN CAS d’exposition prouvée ou suspectée: consulter un médecin.'],
            'P310' => ['Contattare immediatamente un CENTRO ANTIVELENI o un medico.', 'Immediately call a POISON CENTER or doctor.', 'Sofort GIFTINFORMATIONSZENTRUM oder Arzt anrufen.', 'Appeler immédiatement un CENTRE ANTIPOISON ou un médecin.'],
            'P312' => ['In caso di malessere, contattare un CENTRO ANTIVELENI o un medico.', 'Call a POISON CENTER or doctor if you feel unwell.', 'Bei Unwohlsein GIFTINFORMATIONSZENTRUM oder Arzt anrufen.', 'Appeler un CENTRE ANTIPOISON ou un médecin en cas de malaise.'],
            'P314' => ['Consultare un medico in caso di malessere.', 'Get medical advice or attention if you feel unwell.', 'Bei Unwohlsein ärztlichen Rat einholen oder ärztliche Hilfe hinzuziehen.', 'Consulter un médecin en cas de malaise.'],
            'P321' => ['Trattamento specifico (vedere l’etichetta).', 'Specific treatment (see label).', 'Besondere Behandlung (siehe Kennzeichnungsetikett).', 'Traitement spécifique (voir l’étiquette).'],
            'P332+P313' => ['In caso di irritazione della pelle: consultare un medico.', 'If skin irritation occurs: Get medical advice or attention.', 'Bei Hautreizung: Ärztlichen Rat einholen oder ärztliche Hilfe hinzuziehen.', 'En cas d’irritation cutanée: consulter un médecin.'],
            'P337+P313' => ['Se l’irritazione degli occhi persiste: consultare un medico.', 'If eye irritation persists: Get medical advice or attention.', 'Bei anhaltender Augenreizung: Ärztlichen Rat einholen oder ärztliche Hilfe hinzuziehen.', 'Si l’irritation oculaire persiste: consulter un médecin.'],
            'P362+P364' => ['Togliere gli indumenti contaminati e lavarli prima di indossarli nuovamente.', 'Take off contaminated clothing and wash it before reuse.', 'Kontaminierte Kleidung ausziehen und vor erneutem Tragen waschen.', 'Enlever les vêtements contaminés et les laver avant réutilisation.'],
            'P370+P378' => ['In caso di incendio: utilizzare i mezzi di estinzione indicati per estinguere.', 'In case of fire: Use the indicated extinguishing media to extinguish.', 'Bei Brand: Die angegebenen Löschmittel zum Löschen verwenden.', 'En cas d’incendie: utiliser les agents d’extinction indiqués pour l’éteindre.'],
            'P391' => ['Raccogliere il materiale fuoriuscito.', 'Collect spillage.', 'Verschüttete Mengen aufnehmen.', 'Recueillir le produit répandu.'],
            'P403+P233' => ['Conservare in luogo ben ventilato. Tenere il recipiente ben chiuso.', 'Store in a well-ventilated place. Keep container tightly closed.', 'An einem gut belüfteten Ort aufbewahren. Behälter dicht verschlossen halten.', 'Stocker dans un endroit bien ventilé. Maintenir le récipient fermé de manière étanche.'],
            'P403+P235' => ['Conservare in luogo ben ventilato. Tenere in luogo fresco.', 'Store in a well-ventilated place. Keep cool.', 'An einem gut belüfteten Ort aufbewahren. Kühl halten.', 'Stocker dans un endroit bien ventilé. Tenir au frais.'],
            'P405' => ['Conservare sotto chiave.', 'Store locked up.', 'Unter Verschluss aufbewahren.', 'Garder sous clef.'],
            'P501' => ['Smaltire il prodotto o il recipiente in conformità alla normativa vigente.', 'Dispose of contents and container in accordance with the regulations in force.', 'Inhalt und Behälter gemäß den geltenden Vorschriften entsorgen.', 'Éliminer le contenu et le récipient conformément à la réglementation en vigueur.'],
        ];
    }
}
