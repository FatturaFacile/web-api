<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

/**
 * Global starter FAQs of the portal chatbot (Mod 307): how the self-service portal works. They are knowledge base chunks without a company, read-only and
 * visible to every tenant; each company adds its own manuals, warranty terms and FAQs on top. Each entry carries the text in it, en, de and fr (the Italian
 * text serves it-IT and it-CH, the German text de-CH and the French text fr-CH). They state no amount, discount or quantity.
 */
final class PortalChatbotKnowledgeData
{
    /**
     * @return array<string, array{section: string, texts: array<string, array{title: string, content: string}>}>
     */
    public static function faqs(): array
    {
        return [
            'download_invoice' => [
                'section' => 'FAQ 1',
                'texts' => [
                    'it' => ['title' => 'FAQ del portale clienti', 'content' => 'Come scaricare una fattura: accedi al portale, apri la sezione Documenti e scegli la fattura. Con il pulsante PDF scarichi la copia; nella chat puoi anche chiedermi "mostra le mie fatture aperte" e usare il pulsante di scaricamento della scheda.'],
                    'en' => ['title' => 'Customer portal FAQ', 'content' => 'How to download an invoice: sign in to the portal, open the Documents section and pick the invoice. The PDF button downloads the copy; in the chat you can also ask me "show my open invoices" and use the download button of the card.'],
                    'de' => ['title' => 'FAQ des Kundenportals', 'content' => 'So laden Sie eine Rechnung herunter: Melden Sie sich im Portal an, öffnen Sie den Bereich Dokumente und wählen Sie die Rechnung. Mit der PDF-Schaltfläche laden Sie die Kopie herunter; im Chat können Sie auch "zeige meine offenen Rechnungen" fragen und die Download-Schaltfläche der Karte nutzen.'],
                    'fr' => ['title' => 'FAQ du portail client', 'content' => 'Comment télécharger une facture : connectez-vous au portail, ouvrez la section Documents et choisissez la facture. Le bouton PDF télécharge la copie ; dans le chat, vous pouvez aussi me demander « montre mes factures ouvertes » et utiliser le bouton de téléchargement de la fiche.'],
                ],
            ],
            'pay_online' => [
                'section' => 'FAQ 2',
                'texts' => [
                    'it' => ['title' => 'FAQ del portale clienti', 'content' => 'Come pagare online una fattura: dalla scheda della fattura scegli "Paga ora" e il metodo disponibile (TWINT, carta oppure PagoPA). Si apre la pagina di pagamento protetta; a pagamento concluso la fattura risulta saldata automaticamente.'],
                    'en' => ['title' => 'Customer portal FAQ', 'content' => 'How to pay an invoice online: on the invoice card choose "Pay now" and the available method (TWINT, card or PagoPA). The secure payment page opens; once the payment is complete the invoice is marked as settled automatically.'],
                    'de' => ['title' => 'FAQ des Kundenportals', 'content' => 'So bezahlen Sie eine Rechnung online: Wählen Sie auf der Rechnungskarte "Jetzt bezahlen" und die verfügbare Methode (TWINT, Karte oder PagoPA). Die gesicherte Zahlungsseite öffnet sich; nach Abschluss der Zahlung gilt die Rechnung automatisch als beglichen.'],
                    'fr' => ['title' => 'FAQ du portail client', 'content' => 'Comment payer une facture en ligne : sur la fiche de la facture, choisissez « Payer maintenant » et le moyen disponible (TWINT, carte ou PagoPA). La page de paiement sécurisée s’ouvre ; une fois le paiement terminé, la facture est automatiquement marquée comme réglée.'],
                ],
            ],
            'track_order' => [
                'section' => 'FAQ 3',
                'texts' => [
                    'it' => ['title' => 'FAQ del portale clienti', 'content' => 'Come seguire un ordine: chiedimi lo stato indicando il numero d’ordine oppure del documento di trasporto. Ti mostro lo stato, il corriere, il codice di tracking e la consegna prevista; il codice si apre anche dal portale, sezione Documenti.'],
                    'en' => ['title' => 'Customer portal FAQ', 'content' => 'How to follow an order: ask me for its status giving the order number or the delivery note number. I show the status, the carrier, the tracking code and the expected delivery; the code can also be opened from the portal, Documents section.'],
                    'de' => ['title' => 'FAQ des Kundenportals', 'content' => 'So verfolgen Sie eine Bestellung: Fragen Sie mich nach dem Status und nennen Sie die Bestell- oder Lieferscheinnummer. Ich zeige Status, Transporteur, Tracking-Code und voraussichtliche Lieferung; der Code lässt sich auch im Portal im Bereich Dokumente öffnen.'],
                    'fr' => ['title' => 'FAQ du portail client', 'content' => 'Comment suivre une commande : demandez-moi son statut en indiquant le numéro de commande ou de bon de livraison. Je montre le statut, le transporteur, le code de suivi et la livraison prévue ; le code peut aussi s’ouvrir depuis le portail, section Documents.'],
                ],
            ],
            'support_request' => [
                'section' => 'FAQ 4',
                'texts' => [
                    'it' => ['title' => 'FAQ del portale clienti', 'content' => 'Come aprire una richiesta di assistenza o di reso: scrivimi "voglio aprire una richiesta" descrivendo il problema e, se serve, il numero dell’ordine o della fattura. Ricevi subito il numero della richiesta e puoi seguirla nel portale, sezione Assistenza.'],
                    'en' => ['title' => 'Customer portal FAQ', 'content' => 'How to open a support or return request: write "I want to open a request" describing the problem and, if needed, the order or invoice number. You get the request number at once and can follow it in the portal, Support section.'],
                    'de' => ['title' => 'FAQ des Kundenportals', 'content' => 'So eröffnen Sie eine Support- oder Retourenanfrage: Schreiben Sie "ich möchte eine Anfrage eröffnen" und beschreiben Sie das Problem und bei Bedarf die Bestell- oder Rechnungsnummer. Sie erhalten sofort die Anfragenummer und können sie im Portal im Bereich Support verfolgen.'],
                    'fr' => ['title' => 'FAQ du portail client', 'content' => 'Comment ouvrir une demande d’assistance ou de retour : écrivez « je veux ouvrir une demande » en décrivant le problème et, au besoin, le numéro de commande ou de facture. Vous recevez aussitôt le numéro de la demande et pouvez la suivre dans le portail, section Assistance.'],
                ],
            ],
            'talk_to_human' => [
                'section' => 'FAQ 5',
                'texts' => [
                    'it' => ['title' => 'FAQ del portale clienti', 'content' => 'Come parlare con una persona: in qualsiasi momento premi "Parla con un operatore" oppure scrivilo nella chat. Passo la conversazione al servizio clienti insieme a un riepilogo, così non devi ripetere nulla; fuori orario la richiesta resta in coda fino all’apertura.'],
                    'en' => ['title' => 'Customer portal FAQ', 'content' => 'How to talk to a person: at any time press "Talk to a human operator" or write it in the chat. I pass the conversation to customer care together with a summary, so you do not have to repeat anything; outside opening hours the request waits in the queue until the desk opens.'],
                    'de' => ['title' => 'FAQ des Kundenportals', 'content' => 'So sprechen Sie mit einer Person: Drücken Sie jederzeit "Mit einem Mitarbeiter sprechen" oder schreiben Sie es im Chat. Ich übergebe das Gespräch mit einer Zusammenfassung an den Kundendienst, Sie müssen nichts wiederholen; ausserhalb der Öffnungszeiten bleibt die Anfrage in der Warteschlange, bis der Kundendienst öffnet.'],
                    'fr' => ['title' => 'FAQ du portail client', 'content' => 'Comment parler à une personne : à tout moment, appuyez sur « Parler à un opérateur » ou écrivez-le dans le chat. Je transmets la conversation au service clientèle avec un résumé, vous n’avez rien à répéter ; hors des heures d’ouverture, la demande reste en file jusqu’à l’ouverture du service.'],
                ],
            ],
        ];
    }
}
