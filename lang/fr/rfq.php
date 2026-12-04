<?php

declare(strict_types=1);

return [
    'mail' => [
        'invitation_subject' => 'Demande d\'offre :number — :title',
        'invitation_greeting' => 'Bonjour :supplier,',
        'invitation_intro' => ':buyer vous invite à soumettre une offre pour la demande d\'offre :number (:title).',
        'invitation_deadline' => 'Date limite de soumission : :deadline (UTC).',
        'invitation_cta' => 'Ouvrir le portail d\'appel d\'offres',
        'invitation_outro' => 'Ce lien sécurisé est personnel à votre entreprise et expire automatiquement à la date limite.',

        'deadline_extended_subject' => 'Prolongation du délai : Demande d\'offre :number — :title',
        'deadline_extended_body' => 'La date limite de la demande d\'offre :number (:title) émise par :buyer a été prolongée au :deadline (UTC).',

        'award_subject' => 'Notification d\'attribution : Demande d\'offre :number — :title',
        'award_greeting' => 'Félicitations :supplier,',
        'award_body_full' => ':buyer vous a attribué l\'intégralité de la demande d\'offre :number (:title).',
        'award_body_partial' => ':buyer vous a attribué certaines lignes de la demande d\'offre :number (:title).',
        'award_po_numbers' => 'Commande(s) d\'achat générée(s) : :orders',

        'regret_subject' => 'Résultat de l\'appel d\'offres : :number — :title',
        'regret_greeting' => 'Madame, Monsieur (:supplier),',
        'regret_body' => 'Nous vous remercions pour votre participation à la demande d\'offre :number (:title) émise par :buyer. Après évaluation, le marché a été attribué à un autre fournisseur.',

        'cancelled_subject' => 'Avis d\'annulation : Demande d\'offre :number — :title',
        'cancelled_body' => 'Veuillez noter que la demande d\'offre :number (:title) émise par :buyer a été annulée.',
        'cancelled_reason' => 'Motif : :reason',
    ],

    'errors' => [
        'status_not_awardable' => 'Une demande de prix au statut :status ne peut pas être attribuée.',
        'sealed_until_deadline' => 'Les offres restent scellées jusqu\'à l\'expiration du délai de soumission.',
        'bid_not_submitted' => 'L\'offre du fournisseur sélectionnée n\'appartient pas à cette demande de prix ou n\'a pas été soumise.',
        'bid_without_quoted_lines' => 'L\'offre retenue ne contient aucune ligne chiffrée.',
        'split_requires_allocation' => 'L\'attribution partagée requiert au moins une affectation de ligne.',
        'duplicate_split_line' => 'Ligne de demande de prix :line en double dans l\'attribution partagée.',
        'line_not_in_rfq' => 'La ligne de demande de prix :line n\'appartient pas à cette demande.',
        'bid_line_not_submitted' => 'La ligne d\'offre :line n\'appartient pas à une offre soumise de cette demande.',
        'bid_line_mismatch' => 'La ligne d\'offre ne correspond pas à la ligne de demande indiquée.',
        'no_bid_line_award' => 'Impossible d\'attribuer une ligne marquée « Pas d\'offre ».',
        'bid_expired' => 'L\'offre du fournisseur sélectionnée a expiré et ne peut pas être attribuée.',
        'status_not_cancellable' => 'Une demande de prix au statut :status ne peut pas être annulée.',
        'no_open_requisition_lines' => 'Les demandes d\'achat sélectionnées n\'ont plus de lignes ouvertes à chiffrer.',
        'lines_required' => 'Une demande de prix nécessite au moins une ligne.',
        'decline_rfq_closed' => 'Cette demande de prix ne peut plus être refusée.',
        'decline_invitation_closed' => 'Cette invitation ne peut plus être refusée.',
        'status_cannot_extend' => 'Le délai d\'une demande de prix au statut :status ne peut pas être prolongé.',
        'new_deadline_not_future' => 'Le nouveau délai de soumission doit se situer dans le futur.',
        'new_deadline_not_later' => 'Le nouveau délai de soumission doit être postérieur au délai actuel.',
        'status_not_publishable' => 'Une demande de prix au statut :status ne peut pas être publiée.',
        'publish_lines_required' => 'Au moins une ligne est requise avant de publier une demande de prix.',
        'publish_suppliers_required' => 'Au moins un fournisseur qualifié doit être invité avant de publier une demande de prix.',
        'publish_deadline_future' => 'Le délai de soumission doit se situer dans le futur.',
        'invited_supplier_missing' => 'La fiche du fournisseur invité est introuvable.',
        'rfq_not_found' => 'Aucune demande de prix trouvée pour l\'invitation.',
        'not_open_for_bidding' => 'Cette demande de prix n\'est plus ouverte aux offres.',
        'submission_deadline_passed' => 'Le délai de soumission pour cette demande de prix est dépassé.',
        'invitation_not_eligible' => 'Cette invitation ne permet plus de soumettre des offres.',
        'bid_revert_forbidden' => 'Une offre soumise ne peut pas repasser en brouillon ; soumettez plutôt une révision.',
        'bid_line_foreign' => 'La ligne d\'offre :index fait référence à une ligne qui n\'appartient pas à cette demande de prix.',
        'bid_line_duplicate' => 'Ligne de demande de prix :line en double dans l\'offre.',
        'unit_price_required' => 'Un prix unitaire valide et non négatif est requis pour les lignes chiffrées.',
        'bid_requires_quoted_line' => 'Au moins une ligne doit être chiffrée pour soumettre une offre. Si vous ne pouvez pas offrir, utilisez le refus.',
        'bidding_window_closed' => 'La fenêtre de soumission des offres de cette demande de prix est fermée.',
        'status_not_updatable' => 'Une demande de prix au statut :status ne peut pas être modifiée.',
        'suppliers_required' => 'Au moins un fournisseur qualifié doit être sélectionné.',
        'requisition_not_found' => 'La demande d\'achat :id est introuvable dans ce tenant.',
        'requisition_not_approved' => 'La demande d\'achat :number doit être approuvée avant de créer une demande de prix.',
        'requisition_line_exhausted' => 'La ligne de demande :line n\'a plus de quantité à chiffrer.',
        'requisition_line_foreign' => 'La ligne de demande :id n\'appartient pas aux demandes d\'achat approuvées sélectionnées.',
        'source_line_not_found' => 'La ligne de demande source :id est introuvable.',
        'quantity_exceeds_remaining' => 'La quantité chiffrée dépasse la quantité restante à chiffrer pour la ligne de demande « :line ».',
    ],

    'evaluation_weights' => [
        'range' => 'Chaque pondération d\'évaluation doit être comprise entre 0 et 100.',
        'sum' => 'Les pondérations d\'évaluation (prix, délai, note du fournisseur, conditions de paiement) doivent totaliser 100.',
    ],

    'notifications' => [
        'invitation_title' => 'Nouvelle demande de prix :number',
        'invitation_body' => ':buyer vous a invité à soumettre une offre pour :number (:title). Délai de soumission : :deadline (UTC).',
    ],
];
