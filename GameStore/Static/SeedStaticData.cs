using GameStore.Models;

namespace GameStore.Static
{
    public static class SeedStaticData
    {
        internal static readonly string[] Roles = { "Admin", "User" };

        internal static readonly ApplicationUser DefaultAdmin = new ApplicationUser {
            UserName = AdminEmail,
            Email = AdminEmail,
            FullName = "Administrator",
            EmailConfirmed = true,
            Address = "Moscow, Moscow City, 25",
            PhoneNumber = "+79999999999"
        };

        internal const string AdminEmail = "admin@gamestore.com";

        internal const string AdminPassword = "Admin123";

        internal static readonly List<Game> DefaultGames = new List<Game>
        {
            new Game
            {
                Title = "Cyberpunk 2077",
                Description = "Приключенческая RPG в открытом мире Night City",
                Price = 39m,
                Publisher = "CD Projekt Red",
                Genre = "RPG",
                ReleaseDate = new DateTime(2020, 12, 10),
                ImageUrl = "https://cdn.cloudflare.steamstatic.com/steam/apps/1091500/header.jpg",
                InStock = true
            },
            new Game
            {
                Title = "The Witcher 3: Wild Hunt",
                Description = "Эпическая RPG о ведьмаке Геральте из Ривии",
                Price = 24m,
                Publisher = "CD Projekt Red",
                Genre = "RPG",
                ReleaseDate = new DateTime(2015, 5, 19),
                ImageUrl = "https://cdn.cloudflare.steamstatic.com/steam/apps/292030/header.jpg",
                InStock = true
            },
            new Game
            {
                Title = "FIFA 23",
                Description = "Футбольный симулятор с реалистичной физикой",
                Price = 49m,
                Publisher = "EA Sports",
                Genre = "Спортивные",
                ReleaseDate = new DateTime(2022, 9, 27),
                ImageUrl = "https://cdn.cloudflare.steamstatic.com/steam/apps/1811260/header.jpg",
                InStock = true
            },
            new Game
            {
                Title = "Call of Duty: Modern Warfare II",
                Description = "Шутер от первого лица в современной обстановке",
                Price = 69m,
                Publisher = "Activision",
                Genre = "Экшен",
                ReleaseDate = new DateTime(2022, 10, 28),
                ImageUrl = "https://cdn.cloudflare.steamstatic.com/steam/apps/1938090/header.jpg",
                InStock = true
            },
            new Game
            {
                Title = "Elden Ring",
                Description = "Игра в жанре action/RPG в открытом мире",
                Price = 49m,
                Publisher = "Bandai Namco",
                Genre = "RPG",
                ReleaseDate = new DateTime(2022, 2, 25),
                ImageUrl = "https://cdn.cloudflare.steamstatic.com/steam/apps/1245620/header.jpg",
                InStock = true
            },
            new Game
            {
                Title = "Inzoi",
                Description = "Каждая жизнь — это целая история. Пишите свою уникальную историю, управляя Зои и наблюдая за их бытом. Создайте жизнь вашей мечты благодаря эффективным инструментам inZOI!",
                Price = 39m,
                Publisher = "KRAFTON, Inc.",
                Genre = "Приключение",
                ReleaseDate = new DateTime(2024, 7, 19),
                ImageUrl = "https://i.ytimg.com/vi/lM4r_j_tCes/maxresdefault.jpg",
                InStock = true
            },
            new Game
            {
                Title = "Capybaria",
                Description = "Добро пожаловать в мир симулятора жизни капибары! В этой захватывающей игре вы возьмёте на себя роль капибары - самого большого грызуна в мире.\n\nОтправляйтесь на поиск приключений, собирайте пищу и взаимодействуйте с другими видами в поисках дружбы и любви.",
                Price = 8m,
                Publisher = "CDA Games",
                Genre = "Приключение",
                ReleaseDate = new DateTime(2024, 5, 22),
                ImageUrl = "https://i.ytimg.com/vi/hAEGmUzAF60/maxresdefault.jpg",
                InStock = true
            },
            new Game
            {
                Title = "EA SPORTS FC™ 26",
                Description = "Клуб ваш в EA SPORTS FC™ 26. Играйте по-своему с обновленным игровым процессом, основанным на отзывах сообщества, испытаниями «Тренер Live», которые привносят свежие сюжетные линии в новый сезон, и архетипами, вдохновленными величайшими игроками.",
                Price = 79m,
                Publisher = " Electronic Arts",
                Genre = "Спортивные",
                ReleaseDate = new DateTime(2025, 6, 26),
                ImageUrl = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/3405690/2d96aa1b06e453cd62dae9029d412f19e61932c3/header.jpg?t=1765797265",
                InStock = true
            },
            new Game
            {
                Title = "Russian Fishing 4",
                Description = "Russian Fishing 4 - это рыболовный симулятор с элементами RPG, игровой процесс которого основан на концепции открытого мира и полной свободе действий игрока.",
                Price = 4m,
                Publisher = " FishSoft LLC",
                Genre = "Спортивные",
                ReleaseDate = new DateTime(2021, 11, 11),
                ImageUrl = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/766570/header_russian.jpg?t=1752656375",
                InStock = true
            },
            new Game
            {
                Title = "No Man's Sky",
                Description = "No Man's Sky является научно-фантастической игрой об исследованиях и выживании в бесконечной, процедурно генерируемой вселенной.",
                Price = 9m,
                Publisher = " Hello Games",
                Genre = "Приключение",
                ReleaseDate = new DateTime(2016, 8, 12),
                ImageUrl = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/275850/5123063ede60c6db0f79497774f00de784db7358/header_alt_assets_25.jpg?t=1765800348",
                InStock = true
            },
            new Game
            {
                Title = "Megabonk",
                Description = "Разноси бесконечные волны врагов и становись абсурдно сильным! Собирай loot, level-апай, открывай characters и upgrade-ь всё, чтобы собирать уникальные и безумные билды, отражая орды тварей!",
                Price = 7m,
                Publisher = "vedinad",
                Genre = "Экшен",
                ReleaseDate = new DateTime(2025, 9, 18),
                ImageUrl = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/3405340/d06cb39a82a703e42541085fc61b42d80904b3f8/header.jpg?t=1760445338",
                InStock = true
            },
            new Game
            {
                Title = "Lies of P",
                Description = "Lies of P — захватывающая игра в жанре soulslike, в которой знакомный сюжет сказки «Пиноккио» развернется в мрачных, но элегантных декорациях Прекрасной эпохи.",
                Price = 23m,
                Publisher = "NEOWIZ",
                Genre = "Экшен",
                ReleaseDate = new DateTime(2023, 9, 18),
                ImageUrl = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/1627720/header.jpg?t=1764565054",
                InStock = true
            },
            new Game
            {
                Title = "Escape from Tarkov",
                Description = "Escape from Tarkov - хардкорный шутер, где каждый рейд - это игра со смертью. Готовься к рейдам, превозмогай и пробивайся сквозь беспощадных бойцов ЧВК и Диких, пользуйся тактическим преимуществом и забирай самый ценный лут. Ты либо выйдешь живым, либо потеряешь все.",
                Price = 19m,
                Publisher = "Battlestate Games",
                Genre = "Шутер",
                ReleaseDate = new DateTime(2025, 11, 15),
                ImageUrl = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/3932890/e1367f10d469137a2ced522b642a9b1ee10450da/header.jpg?t=1764759405",
                InStock = true
            },
            new Game
            {
                Title = "Once Human",
                Description = "Once Human — многопользовательская игра на выживание с открытым миром, действие которой происходит в странном постапокалиптическом будущем. Объединяйтесь с друзьями и сражайтесь с чудовищными врагами, открывайте тайные заговоры и застраивайте свою личную территорию.",
                Price = 2m,
                Publisher = "Starry Studio",
                Genre = "Шутер",
                ReleaseDate = new DateTime(2024, 10, 9),
                ImageUrl = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/2139460/b8a6806c96f4bbe7cd28d24f0a6e8e0f06773912/header.jpg?t=1765780581",
                InStock = true
            },
            new Game
            {
                Title = "ARC Raiders",
                Description = "ARC Raiders — многопользовательская игра жанра extraction adventure, действие которой разворачивается в суровом будущем на Земле, атакованной загадочными механическими захватчиками ARC.",
                Price = 45m,
                Publisher = "Embark Studios",
                Genre = "Шутер",
                ReleaseDate = new DateTime(2025, 10, 30),
                ImageUrl = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/1808500/b26e2a315d32ef462a07cf0e36eb06a2b810d0c9/header_alt_assets_0.jpg?t=1765441443",
                InStock = true
            },
            new Game
            {
                Title = "The Outlast Trials",
                Description = "Red Barrels invites you to experience mind-numbing terror, this time with friends. Whether you go through the trials alone or in teams, if you survive long enough and complete the therapy, Murkoff will happily let you leave… but will you be the same?",
                Price = 18m,
                Publisher = "Red Barrels",
                Genre = "Хоррор",
                ReleaseDate = new DateTime(2024, 3, 5),
                ImageUrl = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/1304930/e3b40443eb87d075818ec45883d85c1c47d15c00/header.jpg?t=1765832625",
                InStock = true
            },
            new Game
            {
                Title = "Phasmophobia",
                Description = "Phasmophobia is a 4 player online co-op psychological horror. Paranormal activity is on the rise and it's up to you and your team to use all the ghost-hunting equipment at your disposal in order to gather as much evidence as you can.",
                Price = 8m,
                Publisher = "Kinetic Games",
                Genre = "Хоррор",
                ReleaseDate = new DateTime(2020, 9, 18),
                ImageUrl = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/739630/d659babaebeb5c62d0cee4d4206c615578a8ccec/header_alt_assets_6.jpg?t=1765887477",
                InStock = true
            },
            new Game
            {
                Title = "The Walking Dead: The Telltale Definitive Series",
                Description = "The Walking Dead: The Telltale Definitive Series содержит все четыре сезона, дополнение 400 Days и The Walking Dead: Michonne — всего 23 уникальных эпизода, которые подарят игрокам более 50 часов игры.",
                Price = 4m,
                Publisher = "Skybound Games",
                Genre = "Хоррор",
                ReleaseDate = new DateTime(2020, 10, 29),
                ImageUrl = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/1449690/header.jpg?t=1760651835",
                InStock = true
            },
            new Game
            {
                Title = "Bellwright",
                Description = "Основывайте и расширяйте свои поселения, освобождайте земли и помогайте их жителям. Привлекайте других к своему делу, одновременно узнавая больше о жизни, которую вам пришлось оставить позади. Командуйте своими войсками, докажите свою храбрость в бою и закрепите за собой статус героя своего народа.",
                Price = 12m,
                Publisher = "Donkey Crew, Snail Games USA",
                Genre = "Стратегия",
                ReleaseDate = new DateTime(2024, 4, 23),
                ImageUrl = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/1812450/header.jpg?t=1765567894",
                InStock = true
            },
            new Game
            {
                Title = "Stronghold Crusader: Definitive Edition",
                Description = "Осаждайте 20 уникальных вражеских командиров и сражайтесь с друзьями по сети в расширенном ремастере классического симулятора замка. Новые войска, компьютерные соперники, графика, кампании и боевые тропы, а также режим совместной игры и увеличенные карты позволят вам пережить историю заново.",
                Price = 12m,
                Publisher = "Firefly Studios",
                Genre = "Стратегия",
                ReleaseDate = new DateTime(2025, 8, 15),
                ImageUrl = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/3024040/header.jpg?t=1760700009",
                InStock = true
            },
            new Game
            {
                Title = "Frostpunk",
                Description = "Frostpunk – первая игра в жанре 'выживание общества'. Как правитель последнего города на земле вы будете управлять его жителями и инфраструктурой. Какие решения вы примете во имя выживания? Как себя поведете в переломный момент? Кем при этом станете?",
                Price = 13m,
                Publisher = "11 bit studios",
                Genre = "Стратегия",
                ReleaseDate = new DateTime(2018, 4, 24),
                ImageUrl = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/323190/abcd2bf3c275092d637d7dd98e0061dbdd2fd2da/header.jpg?t=1765218599",
                InStock = true
            },
            new Game
            {
                Title = "City Car Driving",
                Description = "City Car Driving – реалистичный симулятор вождения автомобиля, который поможет вам освоить базовые навыки управления машиной в различных дорожных условиях, с погружением в среду, максимально приближенную к реальной.",
                Price = 9m,
                Publisher = "Forward Global Group, Ltd.",
                Genre = "Гонки",
                ReleaseDate = new DateTime(2016, 11, 3),
                ImageUrl = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/493490/header.jpg?t=1698810885",
                InStock = true
            },
            new Game
            {
                Title = "Assetto Corsa",
                Description = "Assetto Corsa v1.16 introduces the new 'Laguna Seca' laser-scanned track, 7 new cars among which the eagerly awaited Alfa Romeo Giulia Quadrifoglio! Check the changelog for further info!",
                Price = 10m,
                Publisher = "Kunos Simulazioni",
                Genre = "Гонки",
                ReleaseDate = new DateTime(2014, 12, 19),
                ImageUrl = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/244210/header.jpg?t=1754985171",
                InStock = true
            },
            new Game
            {
                Title = "Le Mans Ultimate",
                Description = "Le Mans is a continually evolving story... powered by emotion, speed and glory. Le Mans Ultimate - the official game of the FIA World Endurance Championship and 24 Hours of Le Mans.",
                Price = 49m,
                Publisher = "Studio 397",
                Genre = "Гонки",
                ReleaseDate = new DateTime(2025, 8, 22),
                ImageUrl = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/2399420/f510badbf573eecdf529ae735a49331f4b9919be/header.jpg?t=1765459545",
                InStock = true
            },
            new Game
            {
                Title = "Baldur's Gate 3",
                Description = "Соберите отряд и вернитесь в Забытые Королевства. Вас ждет история о дружбе и предательстве, выживании и самопожертвовании, о сладком зове абсолютной власти.",
                Price = 29m,
                Publisher = "Larian Studios",
                Genre = "RPG",
                ReleaseDate = new DateTime(2023, 11, 3),
                ImageUrl = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/1086940/48a2fcbda8565bb45025e98fd8ebde8a7203f6a0/header.jpg?t=1765505948",
                InStock = true
            },
            new Game
            {
                Title = "It Takes Two",
                Description = "Отправьтесь в самое безумное путешествие в жизни в игре It Takes Two. Пригласите друга присоединиться бесплатно благодаря версии для друга*, радостно преодолевая многочисленные испытания.",
                Price = 25m,
                Publisher = "Electronic Arts",
                Genre = "Экшен",
                ReleaseDate = new DateTime(2021, 3, 26),
                ImageUrl = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/1426210/header_russian.jpg?t=1763484491",
                InStock = true
            },
            new Game
            {
                Title = "ULTRAKILL",
                Description = "ULTRAKILL is a fast-paced ultraviolent retro FPS combining the skill-based style scoring from character action games with unadulterated carnage inspired by the best shooters of the '90s. Rip apart your foes with varied destructive weapons and shower in their blood to regain your health.",
                Price = 12m,
                Publisher = "New Blood Interactive",
                Genre = "Шутер",
                ReleaseDate = new DateTime(2020, 9, 3),
                ImageUrl = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/1229490/header.jpg?t=1764923042",
                InStock = true
            },
            new Game
            {
                Title = "Mount & Blade II: Bannerlord",
                Description = "Это стратегическая ролевая игра. Ваш персонаж будет плести интриги, заниматься ремеслами, торговать и воевать в огромной средневековой «песочнице». Командуйте воинами в режиме реального времени. Сражайтесь с видом от первого или третьего лица, осваивая интуитивно понятную систему боевых навыков.",
                Price = 49m,
                Publisher = "TaleWorlds Entertainment",
                Genre = "Стратегия",
                ReleaseDate = new DateTime(2022, 10, 25),
                ImageUrl = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/261550/header.jpg?t=1764252300",
                InStock = true
            },
            new Game
            {
                Title = "Hunting Simulator 2",
                Description = "Вместе с верным охотничьим псом исследуйте просторы техасской пустыни, лесов Колорадо и Европы, чтобы выследить 33 вида диких животных. Выберите снаряжение по вкусу из 160 официальных видов оружия, аксессуаров и одежды для охоты (в том числе от Browning, Winchester и Bushnell).",
                Price = 10m,
                Publisher = "Nacon",
                Genre = "Спортивные",
                ReleaseDate = new DateTime(2020, 8, 16),
                ImageUrl = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/1135910/header.jpg?t=1764149292",
                InStock = true
            },
            new Game
            {
                Title = "BeamNG.drive",
                Description = "Основанный на физике мягких объектов автомобильный симулятор, способный практически на всё.",
                Price = 15m,
                Publisher = "BeamNG",
                Genre = "Гонки",
                ReleaseDate = new DateTime(2015, 5, 29),
                ImageUrl = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/284160/17f8af1312bc48e6cd90e5fb639d4981682af260/header.jpg?t=1765821591",
                InStock = true
            },
            new Game
            {
                Title = "Black Myth: Wukong",
                Description = "Black Myth: Wukong — ролевой боевик по мотивам китайской мифологии. Став Избранным, вы отправитесь в приключение, полное испытаний и чудес, в котором вам предстоит приподнять завесу тайны над великой легендой.",
                Price = 69m,
                Publisher = "Game Science",
                Genre = "Приключение",
                ReleaseDate = new DateTime(2024, 9, 20),
                ImageUrl = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/2358720/header.jpg?t=1760601605",
                InStock = true
            },
            new Game
            {
                Title = "No, I'm not a Human",
                Description = "ВНИМАНИЕ: Не покидайте свои дома. Заприте все двери. Зашторьте все окна. Впускайте в дом только настоящих людей. Все Гости должны быть устранены. Это — история о параноидальном ужасе, поджидающем у конца времён.",
                Price = 13m,
                Publisher = "CRITICAL REFLEX",
                Genre = "Хоррор",
                ReleaseDate = new DateTime(2025, 9, 15),
                ImageUrl = "https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/3180070/fadebc14211b17b5a6603926612ead9294cad9ce/header.jpg?t=1761654689",
                InStock = true
            }
        };
    }
}
