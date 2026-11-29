<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

/**
 * Reference foods of the nutrition practice (Mod 270): nutrients per 100 g (typical values of the common food composition tables, to be checked by the
 * practitioner against the table the practice follows) and the name of every food in it / en / de / fr. The canonical name stored in the table is the
 * English one; the translated label is the NUTRITION.FOOD.<slug> text, where the slug is the English name in lower case with underscores.
 */
final class NutritionFoodData
{
    /**
     * name_en => [category, kcal, proteins, carbs, fats, fiber, unit grams|null, it, de, fr]
     *
     * @return array<string, array{0: string, 1: float, 2: float, 3: float, 4: float, 5: float, 6: float|null, 7: string, 8: string, 9: string}>
     */
    public static function foods(): array
    {
        return [
            'Apple' => ['produce', 52, 0.3, 13.8, 0.2, 2.4, 180, 'Mela', 'Apfel', 'Pomme'],
            'Banana' => ['produce', 89, 1.1, 22.8, 0.3, 2.6, 120, 'Banana', 'Banane', 'Banane'],
            'Orange' => ['produce', 47, 0.9, 11.8, 0.1, 2.4, 150, 'Arancia', 'Orange', 'Orange'],
            'Strawberries' => ['produce', 32, 0.7, 7.7, 0.3, 2.0, null, 'Fragole', 'Erdbeeren', 'Fraises'],
            'Tomato' => ['produce', 18, 0.9, 3.9, 0.2, 1.2, 120, 'Pomodoro', 'Tomate', 'Tomate'],
            'Spinach' => ['produce', 23, 2.9, 3.6, 0.4, 2.2, null, 'Spinaci', 'Spinat', 'Épinards'],
            'Zucchini' => ['produce', 17, 1.2, 3.1, 0.3, 1.0, 200, 'Zucchine', 'Zucchetti', 'Courgettes'],
            'Carrot' => ['produce', 41, 0.9, 9.6, 0.2, 2.8, 80, 'Carota', 'Karotte', 'Carotte'],
            'Broccoli' => ['produce', 34, 2.8, 6.6, 0.4, 2.6, null, 'Broccoli', 'Brokkoli', 'Brocoli'],
            'Potato' => ['produce', 77, 2.0, 17.5, 0.1, 2.2, 150, 'Patata', 'Kartoffel', 'Pomme de terre'],
            'Mixed salad' => ['produce', 15, 1.4, 2.9, 0.2, 1.3, null, 'Insalata mista', 'Gemischter Salat', 'Salade mixte'],
            'Chicken breast' => ['protein_meat_fish', 165, 31.0, 0.0, 3.6, 0.0, null, 'Petto di pollo', 'Pouletbrust', 'Blanc de poulet'],
            'Turkey breast' => ['protein_meat_fish', 135, 30.0, 0.0, 1.0, 0.0, null, 'Petto di tacchino', 'Truthahnbrust', 'Blanc de dinde'],
            'Lean beef' => ['protein_meat_fish', 150, 26.0, 0.0, 5.0, 0.0, null, 'Manzo magro', 'Mageres Rindfleisch', 'Bœuf maigre'],
            'Cooked ham' => ['protein_meat_fish', 145, 21.0, 1.5, 6.0, 0.0, null, 'Prosciutto cotto', 'Kochschinken', 'Jambon cuit'],
            'Salmon' => ['protein_meat_fish', 208, 20.0, 0.0, 13.0, 0.0, null, 'Salmone', 'Lachs', 'Saumon'],
            'Cod' => ['protein_meat_fish', 82, 18.0, 0.0, 0.7, 0.0, null, 'Merluzzo', 'Kabeljau', 'Cabillaud'],
            'Tuna in water' => ['protein_meat_fish', 116, 26.0, 0.0, 1.0, 0.0, 80, 'Tonno al naturale', 'Thunfisch im eigenen Saft', 'Thon au naturel'],
            'Tofu' => ['protein_meat_fish', 76, 8.0, 1.9, 4.8, 0.3, null, 'Tofu', 'Tofu', 'Tofu'],
            'Whole egg' => ['dairy_eggs', 143, 12.6, 0.7, 9.5, 0.0, 60, 'Uovo intero', 'Ei, ganz', 'Œuf entier'],
            'Greek yogurt, fat free' => ['dairy_eggs', 59, 10.0, 3.6, 0.4, 0.0, 125, 'Yogurt greco magro', 'Griechischer Joghurt, fettfrei', 'Yaourt grec 0 %'],
            'Semi-skimmed milk' => ['dairy_eggs', 46, 3.4, 4.9, 1.6, 0.0, null, 'Latte parzialmente scremato', 'Halbfettmilch', 'Lait demi-écrémé'],
            'Parmesan' => ['dairy_eggs', 392, 36.0, 0.0, 28.0, 0.0, null, 'Parmigiano', 'Parmesan', 'Parmesan'],
            'Mozzarella' => ['dairy_eggs', 253, 18.0, 2.2, 19.0, 0.0, 125, 'Mozzarella', 'Mozzarella', 'Mozzarella'],
            'Ricotta' => ['dairy_eggs', 174, 11.0, 3.0, 13.0, 0.0, null, 'Ricotta', 'Ricotta', 'Ricotta'],
            'Cottage cheese' => ['dairy_eggs', 98, 11.0, 3.4, 4.3, 0.0, null, 'Fiocchi di latte', 'Hüttenkäse', 'Fromage cottage'],
            'Dry pasta' => ['grains_legumes', 352, 12.5, 72.0, 1.5, 3.0, null, 'Pasta secca', 'Teigwaren, trocken', 'Pâtes sèches'],
            'White rice, raw' => ['grains_legumes', 358, 6.7, 79.0, 0.6, 1.3, null, 'Riso bianco crudo', 'Weisser Reis, roh', 'Riz blanc cru'],
            'Whole wheat bread' => ['grains_legumes', 247, 13.0, 41.0, 3.4, 7.0, 40, 'Pane integrale', 'Vollkornbrot', 'Pain complet'],
            'White bread' => ['grains_legumes', 265, 9.0, 49.0, 3.2, 2.7, 40, 'Pane bianco', 'Weissbrot', 'Pain blanc'],
            'Rolled oats' => ['grains_legumes', 389, 16.9, 66.0, 6.9, 10.6, null, 'Fiocchi d’avena', 'Haferflocken', 'Flocons d’avoine'],
            'Dried lentils' => ['grains_legumes', 352, 25.0, 60.0, 1.1, 11.0, null, 'Lenticchie secche', 'Linsen, trocken', 'Lentilles sèches'],
            'Dried chickpeas' => ['grains_legumes', 364, 19.0, 61.0, 6.0, 17.0, null, 'Ceci secchi', 'Kichererbsen, trocken', 'Pois chiches secs'],
            'Rusks' => ['grains_legumes', 400, 11.0, 72.0, 6.0, 4.0, 8, 'Fette biscottate', 'Zwieback', 'Biscottes'],
            'Quinoa' => ['grains_legumes', 368, 14.0, 64.0, 6.0, 7.0, null, 'Quinoa', 'Quinoa', 'Quinoa'],
            'Olive oil' => ['fats_oils', 884, 0.0, 0.0, 100.0, 0.0, null, 'Olio extravergine d’oliva', 'Olivenöl', 'Huile d’olive'],
            'Almonds' => ['fats_oils', 579, 21.0, 22.0, 50.0, 12.0, null, 'Mandorle', 'Mandeln', 'Amandes'],
            'Walnuts' => ['fats_oils', 654, 15.0, 14.0, 65.0, 6.7, null, 'Noci', 'Baumnüsse', 'Noix'],
            'Butter' => ['fats_oils', 717, 0.9, 0.1, 81.0, 0.0, null, 'Burro', 'Butter', 'Beurre'],
            'Peanut butter' => ['fats_oils', 588, 25.0, 20.0, 50.0, 6.0, null, 'Burro di arachidi', 'Erdnussbutter', 'Beurre de cacahuète'],
            'Coffee' => ['beverages_other', 2, 0.1, 0.0, 0.0, 0.0, null, 'Caffè', 'Kaffee', 'Café'],
            'Orange juice' => ['beverages_other', 45, 0.7, 10.4, 0.2, 0.2, null, 'Succo d’arancia', 'Orangensaft', 'Jus d’orange'],
            'Dark chocolate' => ['beverages_other', 546, 4.9, 61.0, 31.0, 7.0, null, 'Cioccolato fondente', 'Zartbitterschokolade', 'Chocolat noir'],
            'Honey' => ['beverages_other', 304, 0.3, 82.0, 0.0, 0.2, null, 'Miele', 'Honig', 'Miel'],
            'Whey protein powder' => ['beverages_other', 380, 80.0, 8.0, 6.0, 0.0, null, 'Proteine del siero in polvere', 'Molkenproteinpulver', 'Protéines de lactosérum en poudre'],
        ];
    }

    public static function slug(string $nameEn): string
    {
        return trim((string) preg_replace('/[^a-z0-9]+/', '_', strtolower($nameEn)), '_');
    }

    /**
     * The NUTRITION.FOOD.<slug> labels as [it, en, de, fr] tuples.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function translations(): array
    {
        $texts = [];

        foreach (self::foods() as $nameEn => $food) {
            $texts['NUTRITION.FOOD.'.self::slug($nameEn)] = [$food[7], $nameEn, $food[8], $food[9]];
        }

        return $texts;
    }
}
