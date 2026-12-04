using EnglishGrammarTrainer.Models;

namespace EnglishGrammarTrainer.Services;

public class GrammarTheoryService
{
    public List<GrammarSection> GetPresentSimpleSections()
    {
        return new List<GrammarSection>
        {
            new GrammarSection
            {
                Title = "Usage",
                Subtitle = "Zastosowanie",
                Description = "Czasu Present Simple używamy do opisywania nawyków, regularnych czynności, faktów, stanów oraz ustalonych harmonogramów.",
                Examples = new List<GrammarExample>
                {
                    new GrammarExample
                    {
                        English = "I work every day.",
                        Polish = "Pracuję każdego dnia."
                    },
                    new GrammarExample
                    {
                        English = "She plays tennis every Monday.",
                        Polish = "Ona gra w tenisa w każdy poniedziałek."
                    },
                    new GrammarExample
                    {
                        English = "The Earth goes around the Sun.",
                        Polish = "Ziemia krąży wokół Słońca."
                    },
                    new GrammarExample
                    {
                        English = "The train leaves at eight.",
                        Polish = "Pociąg odjeżdża o ósmej."
                    }
                }
            },

            new GrammarSection
            {
                Title = "Affirmative sentences",
                Subtitle = "Zdania twierdzące",
                Description = "Dla I, you, we, they stosujemy podstawową formę czasownika. Dla he, she, it dodajemy odpowiednią końcówkę: -s, -es lub -ies.",
                Formula = "Subject + verb (s/es/ies) + ...",
                Examples = new List<GrammarExample>
                {
                    new GrammarExample
                    {
                        English = "I play football.",
                        Polish = "Gram w piłkę nożną."
                    },
                    new GrammarExample
                    {
                        English = "She plays football.",
                        Polish = "Ona gra w piłkę nożną."
                    },
                    new GrammarExample
                    {
                        English = "He watches television.",
                        Polish = "On ogląda telewizję."
                    },
                    new GrammarExample
                    {
                        English = "They study English.",
                        Polish = "Oni uczą się angielskiego."
                    }
                }
            },

            new GrammarSection
            {
                Title = "Negative sentences",
                Subtitle = "Zdania przeczące",
                Description = "Dla I, you, we, they używamy do not (don't). Dla he, she, it używamy does not (doesn't). Po operatorze czasownik występuje w formie podstawowej.",
                Formula = "Subject + do/does + not + base verb + ...",
                Examples = new List<GrammarExample>
                {
                    new GrammarExample
                    {
                        English = "I don't like coffee.",
                        Polish = "Nie lubię kawy."
                    },
                    new GrammarExample
                    {
                        English = "She doesn't work on Sundays.",
                        Polish = "Ona nie pracuje w niedziele."
                    },
                    new GrammarExample
                    {
                        English = "They don't speak German.",
                        Polish = "Oni nie mówią po niemiecku."
                    }
                }
            },

            new GrammarSection
            {
                Title = "Questions",
                Subtitle = "Zdania pytające",
                Description = "Pytania ogólne rozpoczynamy od operatora do lub does. W pytaniach szczegółowych możemy użyć słów takich jak what, where, when, why oraz how.",
                Formula = "(Question word) + do/does + subject + base verb + ...?",
                Examples = new List<GrammarExample>
                {
                    new GrammarExample
                    {
                        English = "Do you like music?",
                        Polish = "Czy lubisz muzykę?"
                    },
                    new GrammarExample
                    {
                        English = "Does he play tennis?",
                        Polish = "Czy on gra w tenisa?"
                    },
                    new GrammarExample
                    {
                        English = "Where does she live?",
                        Polish = "Gdzie ona mieszka?"
                    },
                    new GrammarExample
                    {
                        English = "When do they start work?",
                        Polish = "Kiedy oni zaczynają pracę?"
                    }
                }
            },

            new GrammarSection
            {
                Title = "Short answers",
                Subtitle = "Krótkie odpowiedzi",
                Description = "W krótkich odpowiedziach używamy odpowiedniego zaimka oraz operatora do, does, don't lub doesn't. Nie powtarzamy głównego czasownika.",
                Formula = "Yes, subject + do/does.\nNo, subject + don't/doesn't.",
                Examples = new List<GrammarExample>
                {
                    new GrammarExample
                    {
                        English = "Do you like tea? Yes, I do.",
                        Polish = "Czy lubisz herbatę? Tak."
                    },
                    new GrammarExample
                    {
                        English = "Does she work here? No, she doesn't.",
                        Polish = "Czy ona tutaj pracuje? Nie."
                    },
                    new GrammarExample
                    {
                        English = "Do they speak English? Yes, they do.",
                        Polish = "Czy oni mówią po angielsku? Tak."
                    }
                }
            },

            new GrammarSection
            {
                Title = "Time expressions",
                Subtitle = "Określenia czasu",
                Description = "Typowe określenia czasu to: always (zawsze), usually (zazwyczaj), often (często), sometimes (czasami), rarely (rzadko), never (nigdy), every day (codziennie), once a week (raz w tygodniu). Przysłówki częstotliwości zazwyczaj występują przed głównym czasownikiem, ale po czasowniku to be.",
                Examples = new List<GrammarExample>
                {
                    new GrammarExample
                    {
                        English = "I always eat breakfast.",
                        Polish = "Zawsze jem śniadanie."
                    },
                    new GrammarExample
                    {
                        English = "She often reads books.",
                        Polish = "Ona często czyta książki."
                    },
                    new GrammarExample
                    {
                        English = "He is usually happy.",
                        Polish = "On zazwyczaj jest szczęśliwy."
                    },
                    new GrammarExample
                    {
                        English = "We go swimming once a week.",
                        Polish = "Chodzimy pływać raz w tygodniu."
                    }
                }
            },

            new GrammarSection
            {
                Title = "Special rules",
                Subtitle = "Szczególne zasady",
                Description = "W trzeciej osobie liczby pojedynczej:\n\n" +
                              "• Zazwyczaj dodajemy -s: work → works.\n" +
                              "• Po -s, -sh, -ch, -x, -z oraz w czasownikach go i do dodajemy -es.\n" +
                              "• Po spółgłosce + y zamieniamy y na -ies: study → studies.\n" +
                              "• Po samogłosce + y dodajemy -s: play → plays.\n" +
                              "• Have zmienia się na has.\n\n" +
                              "Czasownik to be ma formy am, is, are. W pytaniach i przeczeniach nie używamy z nim operatorów do i does.\n\n" +
                              "W pytaniach o podmiot również nie używamy operatora do/does, np. Who works here?",
                Examples = new List<GrammarExample>
                {
                    new GrammarExample
                    {
                        English = "She studies English.",
                        Polish = "Ona uczy się angielskiego."
                    },
                    new GrammarExample
                    {
                        English = "He has a dog.",
                        Polish = "On ma psa."
                    },
                    new GrammarExample
                    {
                        English = "She is a teacher.",
                        Polish = "Ona jest nauczycielką."
                    },
                    new GrammarExample
                    {
                        English = "They aren't tired.",
                        Polish = "Oni nie są zmęczeni."
                    },
                    new GrammarExample
                    {
                        English = "Are you ready?",
                        Polish = "Czy jesteś gotowy?"
                    }
                }
            },

            new GrammarSection
            {
                Title = "Common mistakes",
                Subtitle = "Najczęstsze błędy",
                Description = "Pamiętaj o końcówce -s w zdaniach twierdzących z he, she, it. Po does i doesn't używaj podstawowej formy czasownika. Nie używaj do/does z czasownikiem to be.",
                Examples = new List<GrammarExample>
                {
                    new GrammarExample
                    {
                        English = "Incorrect: She play tennis.\nCorrect: She plays tennis.",
                        Polish = "Ona gra w tenisa."
                    },
                    new GrammarExample
                    {
                        English = "Incorrect: He doesn't likes coffee.\nCorrect: He doesn't like coffee.",
                        Polish = "On nie lubi kawy."
                    },
                    new GrammarExample
                    {
                        English = "Incorrect: Does she works here?\nCorrect: Does she work here?",
                        Polish = "Czy ona tutaj pracuje?"
                    },
                    new GrammarExample
                    {
                        English = "Incorrect: Do you are happy?\nCorrect: Are you happy?",
                        Polish = "Czy jesteś szczęśliwy?"
                    }
                }
            }
        };
    }

    public List<GrammarSection> GetPastSimpleSections()
    {
        return new List<GrammarSection>
    {
        new GrammarSection
        {
            Title = "Usage",
            Subtitle = "Zastosowanie",
            Description = "Czasu Past Simple używamy do opisywania zakończonych czynności, wydarzeń, stanów oraz nawyków z przeszłości.",
            Examples = new List<GrammarExample>
            {
                new GrammarExample
                {
                    English = "I worked yesterday.",
                    Polish = "Pracowałem wczoraj."
                },
                new GrammarExample
                {
                    English = "She visited London last year.",
                    Polish = "Ona odwiedziła Londyn w zeszłym roku."
                },
                new GrammarExample
                {
                    English = "They lived in Poland in 2010.",
                    Polish = "Oni mieszkali w Polsce w 2010 roku."
                },
                new GrammarExample
                {
                    English = "He played football every day as a child.",
                    Polish = "Jako dziecko codziennie grał w piłkę nożną."
                }
            }
        },

        new GrammarSection
        {
            Title = "Affirmative sentences",
            Subtitle = "Zdania twierdzące",
            Description = "W zdaniach twierdzących używamy czasowników w formie przeszłej. Do czasowników regularnych dodajemy końcówkę -ed lub -d. Czasowniki nieregularne mają własne formy przeszłe.",
            Formula = "Subject + past form of verb + ...",
            Examples = new List<GrammarExample>
            {
                new GrammarExample
                {
                    English = "I watched a film.",
                    Polish = "Obejrzałem film."
                },
                new GrammarExample
                {
                    English = "She studied English.",
                    Polish = "Ona uczyła się angielskiego."
                },
                new GrammarExample
                {
                    English = "He went to school.",
                    Polish = "On poszedł do szkoły."
                },
                new GrammarExample
                {
                    English = "They bought a new car.",
                    Polish = "Oni kupili nowy samochód."
                }
            }
        },

        new GrammarSection
        {
            Title = "Negative sentences",
            Subtitle = "Zdania przeczące",
            Description = "W przeczeniach używamy operatora did not (didn't) dla wszystkich osób. Po operatorze czasownik występuje w formie podstawowej.",
            Formula = "Subject + did not + base verb + ...",
            Examples = new List<GrammarExample>
            {
                new GrammarExample
                {
                    English = "I didn't watch television.",
                    Polish = "Nie oglądałem telewizji."
                },
                new GrammarExample
                {
                    English = "She didn't go to work.",
                    Polish = "Ona nie poszła do pracy."
                },
                new GrammarExample
                {
                    English = "They didn't buy a car.",
                    Polish = "Oni nie kupili samochodu."
                }
            }
        },

        new GrammarSection
        {
            Title = "Questions",
            Subtitle = "Zdania pytające",
            Description = "Pytania ogólne rozpoczynamy od operatora did. W pytaniach szczegółowych możemy użyć słów what, where, when, why oraz how. Po did stosujemy podstawową formę czasownika.",
            Formula = "(Question word) + did + subject + base verb + ...?",
            Examples = new List<GrammarExample>
            {
                new GrammarExample
                {
                    English = "Did you watch the film?",
                    Polish = "Czy obejrzałeś film?"
                },
                new GrammarExample
                {
                    English = "Did she visit London?",
                    Polish = "Czy ona odwiedziła Londyn?"
                },
                new GrammarExample
                {
                    English = "Where did he go?",
                    Polish = "Dokąd on poszedł?"
                },
                new GrammarExample
                {
                    English = "When did they arrive?",
                    Polish = "Kiedy oni przyjechali?"
                }
            }
        },

        new GrammarSection
        {
            Title = "Short answers",
            Subtitle = "Krótkie odpowiedzi",
            Description = "W krótkich odpowiedziach używamy odpowiedniego zaimka oraz operatora did lub didn't. Nie powtarzamy głównego czasownika.",
            Formula = "Yes, subject + did.\nNo, subject + didn't.",
            Examples = new List<GrammarExample>
            {
                new GrammarExample
                {
                    English = "Did you work yesterday? Yes, I did.",
                    Polish = "Czy pracowałeś wczoraj? Tak."
                },
                new GrammarExample
                {
                    English = "Did she call you? No, she didn't.",
                    Polish = "Czy ona do ciebie zadzwoniła? Nie."
                },
                new GrammarExample
                {
                    English = "Did they arrive on time? Yes, they did.",
                    Polish = "Czy oni przyjechali na czas? Tak."
                }
            }
        },

        new GrammarSection
        {
            Title = "Time expressions",
            Subtitle = "Określenia czasu",
            Description = "Typowe określenia czasu to: yesterday (wczoraj), last week (w zeszłym tygodniu), last month (w zeszłym miesiącu), last year (w zeszłym roku), two days ago (dwa dni temu), in 2010 (w 2010 roku).",
            Examples = new List<GrammarExample>
            {
                new GrammarExample
                {
                    English = "I called her yesterday.",
                    Polish = "Zadzwoniłem do niej wczoraj."
                },
                new GrammarExample
                {
                    English = "We visited Paris last week.",
                    Polish = "Odwiedziliśmy Paryż w zeszłym tygodniu."
                },
                new GrammarExample
                {
                    English = "He arrived two days ago.",
                    Polish = "On przyjechał dwa dni temu."
                },
                new GrammarExample
                {
                    English = "She finished school in 2010.",
                    Polish = "Ona ukończyła szkołę w 2010 roku."
                }
            }
        },

        new GrammarSection
        {
            Title = "Special rules",
            Subtitle = "Szczególne zasady",
            Description = "Czasowniki regularne:\n\n" +
                          "• Zazwyczaj dodajemy -ed: work → worked.\n" +
                          "• Po końcowym -e dodajemy -d: live → lived.\n" +
                          "• Po spółgłosce + y zamieniamy y na -ied: study → studied.\n" +
                          "• Po samogłosce + y dodajemy -ed: play → played.\n" +
                          "• W niektórych czasownikach podwajamy końcową spółgłoskę: stop → stopped.\n\n" +
                          "Czasowniki nieregularne mają własne formy: go → went, see → saw, buy → bought.\n\n" +
                          "Czasownik to be ma formy was (I, he, she, it) oraz were (you, we, they). W pytaniach i przeczeniach nie używamy z nim operatora did.\n\n" +
                          "W zwykłych pytaniach o podmiot również nie używamy did, np. Who called you?",
            Examples = new List<GrammarExample>
            {
                new GrammarExample
                {
                    English = "She studied English.",
                    Polish = "Ona uczyła się angielskiego."
                },
                new GrammarExample
                {
                    English = "He went home.",
                    Polish = "On poszedł do domu."
                },
                new GrammarExample
                {
                    English = "I was tired.",
                    Polish = "Byłem zmęczony."
                },
                new GrammarExample
                {
                    English = "They weren't at home.",
                    Polish = "Nie było ich w domu."
                },
                new GrammarExample
                {
                    English = "Were you happy?",
                    Polish = "Czy byłeś szczęśliwy?"
                }
            }
        },

        new GrammarSection
        {
            Title = "Common mistakes",
            Subtitle = "Najczęstsze błędy",
            Description = "Po did i didn't zawsze używamy podstawowej formy czasownika. Pamiętaj o formach nieregularnych oraz o poprawnym stosowaniu was i were.",
            Examples = new List<GrammarExample>
            {
                new GrammarExample
                {
                    English = "Incorrect: She go to school yesterday.\nCorrect: She went to school yesterday.",
                    Polish = "Ona poszła wczoraj do szkoły."
                },
                new GrammarExample
                {
                    English = "Incorrect: He didn't went home.\nCorrect: He didn't go home.",
                    Polish = "On nie poszedł do domu."
                },
                new GrammarExample
                {
                    English = "Incorrect: Did she watched TV?\nCorrect: Did she watch TV?",
                    Polish = "Czy ona oglądała telewizję?"
                },
                new GrammarExample
                {
                    English = "Incorrect: They was tired.\nCorrect: They were tired.",
                    Polish = "Oni byli zmęczeni."
                }
            }
        }
    };
    }
}