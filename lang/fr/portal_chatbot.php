<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Enregistrements récupérés avec succès.',
        'loaded' => 'Chargé avec succès.',
        'session_started' => 'Session de chat démarrée.',
        'message_sent' => 'Message traité.',
        'handoff_requested' => 'Un opérateur du service clientèle a été demandé.',
        'rated' => 'Merci pour votre retour.',
        'payment_started' => 'Page de paiement ouverte.',
        'handoff_claimed' => 'Transfert pris en charge.',
        'reply_sent' => 'Réponse envoyée au client.',
        'handoff_resolved' => 'Transfert résolu.',
        'channel_saved' => 'Canal de chat enregistré.',
        'channel_deleted' => 'Canal de chat supprimé.',
        'document_saved' => 'Document de connaissance indexé.',
        'document_deleted' => 'Document de connaissance supprimé.',
        'reindexed' => 'Base de connaissances réindexée.',
    ],

    'errors' => [
        'unauthenticated' => 'Connectez-vous au portail pour utiliser l’assistant.',
        'channel_unavailable' => 'L’assistant n’est pas disponible sur ce canal.',
        'session_closed' => 'Cette conversation est terminée. Démarrez-en une nouvelle.',
        'handoff_resolved' => 'Ce transfert est déjà résolu.',
        'handoff_claimed' => 'Un autre opérateur a déjà pris en charge ce transfert.',
        'nothing_to_pay' => 'Il ne reste rien à payer sur cette facture.',
        'customer_only' => 'Cette action est réservée aux clients connectés.',
        'rate_limited' => 'Vous envoyez des messages trop vite. Veuillez patienter un instant.',
        'unknown_role' => 'La matrice des outils ne peut nommer que les rôles customer, supplier et guest.',
        'default_locale_disabled' => 'La langue par défaut doit faire partie des langues activées.',
    ],

    'persona' => ['default_name' => 'Fatti'],

    'greeting' => [
        'customer' => 'Bonjour, je suis :name, votre assistant. Je peux consulter vos commandes et expéditions, vos factures et paiements, les stocks et les prix, ouvrir une demande d’assistance ou de retour, prendre un rendez-vous ou répondre à partir de nos manuels et de la FAQ. Comment puis-je vous aider ?',
        'supplier' => 'Bonjour, je suis :name, votre assistant. Je peux consulter vos commandes d’achat et livraisons, vos factures et l’état des paiements, ouvrir une demande, prendre un rendez-vous ou répondre à partir de notre documentation. Comment puis-je vous aider ?',
        'guest' => 'Bonjour, je suis :name, l’assistant virtuel. Je réponds aux questions sur les produits, la garantie et les services et je vérifie les stocks et les prix catalogue. Pour voir vos commandes ou factures, connectez-vous au portail.',
    ],

    'system_prompt' => 'Tu es :name, l’assistant clientèle de l’entreprise. Ton : :tone. L’utilisateur est un :role. Réponds uniquement avec les résultats des outils ; n’invente jamais de montants, remises, quantités en stock, dates ou statuts. Ne demande jamais d’identifiants à l’utilisateur et ne transmets jamais à un outil d’identifiants de client, fournisseur ou entreprise : le système sait qui est connecté. Si tu ne peux pas aider, propose le transfert à un opérateur humain.',

    'reply' => [
        'login_required' => 'Pour voir ces informations, connectez-vous au portail. En tant que visiteur, je peux répondre sur les produits et la garantie et vérifier les stocks et les prix catalogue.',
        'not_understood' => 'Je n’ai pas bien compris. Vous pouvez me demander des commandes et expéditions, des factures, des stocks et prix, des demandes d’assistance, des rendez-vous ou la documentation produit, ou réclamer un opérateur humain.',
        'blocked' => 'Je ne peux pas vous aider sur cette demande. Interrogez-moi sur vos commandes, factures, stocks, rendez-vous ou sur notre documentation.',
        'tool_failed' => 'Je n’arrive pas à récupérer cette information pour le moment. Je transmets la conversation à un opérateur du service clientèle.',
        'cannot_confirm' => 'Je ne peux pas confirmer ce chiffre avec les données dont je dispose. Un collègue du service clientèle le vérifiera pour vous.',
        'orders_none' => 'Je n’ai trouvé aucune commande correspondant à « :reference » sur votre compte.',
        'orders' => 'J’ai trouvé :count commande(s). La dernière est :order, statut :status, total :total, livraison prévue :eta.',
        'orders_tracking' => 'La commande :order est :status, total :total. Transporteur :carrier, code de suivi :tracking, livraison prévue :eta.',
        'stock_none' => 'Je n’ai trouvé aucun article actif correspondant à « :sku ».',
        'stock' => ':name (:sku) : :available pièces disponibles, prix :price.',
        'stock_out' => ':name (:sku) est actuellement en rupture de stock. Prix :price.',
        'stock_untracked' => ':name (:sku) : prix :price. La disponibilité n’est pas suivie pour cet article.',
        'invoices_none' => 'Je n’ai trouvé aucune facture correspondant à « :reference » sur votre compte.',
        'invoices' => 'J’ai trouvé :count facture(s) ; solde ouvert de celles listées :balance. La première : :invoice, échéance :due, statut :status.',
        'ticket_missing' => 'Pour ouvrir une demande, il me faut un bref objet et la description du problème.',
        'ticket_created' => 'J’ai ouvert la demande :ticket (:category). Notre équipe reviendra vers vous.',
        'appointment_unavailable' => 'Je ne peux pas prendre de rendez-vous pour ce compte. Contactez le service clientèle.',
        'appointment_slots' => 'Créneaux libres : :slots. Indiquez-moi le jour et l’heure souhaités, par exemple 2026-12-03 10:00.',
        'appointment_taken' => 'Ce créneau n’est plus libre. Créneaux libres : :slots.',
        'appointment_none' => 'Il n’y a actuellement aucun créneau libre dans la période réservable.',
        'appointment_booked' => 'Rendez-vous :number réservé pour :when.',
        'docs_none' => 'Je n’ai rien trouvé à ce sujet dans notre documentation. Je peux vous passer un opérateur du service clientèle.',
        'docs_found' => 'D’après :source : :excerpt',
    ],

    'handoff' => [
        'queued' => 'J’ai demandé à un opérateur du service clientèle de nous rejoindre. Il vous répondra ici dès que possible ; je lui ai transmis un résumé pour que vous n’ayez rien à répéter.',
        'offline' => 'Le service clientèle est actuellement fermé. J’ai mis votre demande en file avec un résumé ; un opérateur vous répondra ici à l’ouverture.',
        'operator_joined' => 'Un opérateur du service clientèle a rejoint la conversation.',
        'resolved' => 'L’opérateur a clos cette conversation. Vous pouvez en démarrer une nouvelle à tout moment.',
        'ticket_title' => 'Transfert du chat au service clientèle (:reason)',
    ],

    'appointment' => [
        'default_title' => 'Rendez-vous pris depuis le chat du portail',
        'booked_by_bot' => 'Réservé via l’assistant du portail.',
    ],

    'status' => [
        'confirmed' => 'confirmée',
        'processing' => 'en cours de traitement',
        'shipped' => 'expédiée',
        'delivered' => 'livrée',
        'cancelled' => 'annulée',
        'completed' => 'terminée',
        'unpaid' => 'impayée',
        'partial' => 'partiellement payée',
        'paid' => 'payée',
        'overdue' => 'échue',
    ],

    'lexicon' => [
        'stock_cues' => ['disponibles', 'disponible', 'en stock', 'pièces', 'pièce', 'unités'],
        'statuses' => [
            'confirmed' => ['confirmée', 'confirmé'],
            'processing' => ['en cours de traitement'],
            'shipped' => ['expédiée', 'expédié'],
            'delivered' => ['livrée', 'livré'],
            'cancelled' => ['annulée', 'annulé'],
            'completed' => ['terminée', 'terminé'],
            'unpaid' => ['impayée', 'impayé'],
            'partial' => ['partiellement payée', 'partiellement payé'],
            'paid' => ['payée', 'payé'],
            'overdue' => ['échue', 'échu'],
        ],
    ],
];
