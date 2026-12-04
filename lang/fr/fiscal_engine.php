<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Données du moteur fiscal chargées.',
        'loaded' => 'Données du moteur fiscal chargées.',
        'created' => 'Règle fiscale créée.',
        'updated' => 'Règle fiscale mise à jour.',
        'deleted' => 'Règle fiscale supprimée.',
        'preflight_done' => 'Le document a été vérifié par rapport à son schéma.',
    ],
    'errors' => [
        'unsupported_country' => 'Aucun moteur fiscal n’est disponible pour le pays :country.',
        'rule_not_found' => 'Aucune règle :type :code n’est valide en :country le :date.',
        'rule_period_overlap' => 'Une règle :type :code pour :country couvre déjà une partie de cette période.',
        'unknown_xml_schema' => 'Le schéma XML :schema n’est pas enregistré.',
        'xml_schema_undetected' => 'Le schéma du document n’a pas été reconnu : indiquer l’identifiant du schéma.',
        'xml_schema_invalid' => 'Le document n’est pas conforme au schéma :schema (:count violations, la première : :first).',
        'xml_malformed' => 'Le document n’est pas un XML bien formé.',
        'xml_doctype_refused' => 'Les documents avec déclaration DOCTYPE ou entité sont refusés.',
        'xsd_validation_failed' => 'Le document n’est pas conforme au schéma.',
        'pain_version_unsupported' => 'L’espace de noms ISO 20022 :namespace n’est pas une version pain.001 prise en charge.',
        'xbrl_schema_ref_missing' => 'L’instance XBRL n’a pas de schemaRef vers le point d’entrée de la taxonomie.',
        'xbrl_schema_ref_href_missing' => 'Le schemaRef XBRL n’a pas de xlink:href.',
        'xbrl_context_missing' => 'L’instance XBRL n’a aucun contexte.',
        'xbrl_fact_context' => 'Le fait :fact renvoie au contexte inconnu « :context ».',
        'xbrl_fact_unit' => 'Le fait :fact renvoie à l’unité inconnue « :unit ».',
    ],
];
