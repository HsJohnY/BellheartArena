using TeamCherry.Localization;

namespace BellheartArena
{
    // 只翻译试炼自有文本。首领、地点和纹章从游戏当前语言读取。
    internal static class Words
    {
        internal static LanguageCode Code => Language.CurrentLanguage();
        static string Pick(string zh, string tw, string en, string de, string es, string fr,
            string it, string ja, string ko, string pt, string ru) => Code switch
        {
            LanguageCode.ZH => zh, LanguageCode.ZH_TW => tw, LanguageCode.DE => de,
            LanguageCode.ES => es, LanguageCode.FR => fr, LanguageCode.IT => it,
            LanguageCode.JA => ja, LanguageCode.KO => ko, LanguageCode.PT => pt,
            LanguageCode.RU => ru, _ => en
        };

        internal static string Title => Pick(
            "钟心试炼场", "鐘心試煉場", "Bellhart Arena", "Kampfarena", "Arena de combate", "Arène des échos", "Arena degli echi", "鐘の街の試練場", "종마을 투기장", "Arena dos ecos", "Арена эха");
        internal static string Wish => Pick(
            "余响之约", "餘響之約", "A Toll for Echoes", "Ruf der Echos", "Ecos de antaño", "Le prix des échos", "Echi del passato", "残響の誓い", "메아리의 서약", "Ecos do passado", "Зов эха");
        internal static string Kind => Pick(
            "试炼", "試煉", "Trial", "Prüfung", "Prueba", "Épreuve", "Prova", "試練", "시련", "Provação", "Испытание");
        internal static string Story => Pick(
            "献上一枚念珠，让旧日强敌在钟声中重现。",
            "獻上一枚念珠，讓舊日強敵在鐘聲中重現。",
            "Offer one Rosary. Let the bell call back the foes of old.",
            "Spende eine Rosenkranzperle. Möge die Glocke alte Feinde zurückrufen.",
            "Ofrece un rosario para que la campana evoque a tus viejos rivales.",
            "Offrez une perle de chapelet. Que la cloche rappelle vos ennemis d’antan.",
            "Offri un rosario. Che la campana richiami i nemici di un tempo.",
            "数珠を一つ捧げよ。鐘の音がかつての強敵を呼び戻す。",
            "묵주 하나를 바치면 종소리가 옛 적들을 불러옵니다.",
            "Ofereça uma conta de rosário. Que o sino chame os antigos inimigos.",
            "Поднесите одну бусину, и звон колокола вернёт былых врагов.");
        internal static string Instructions => Pick(
            "在镇中长椅旁或坐下时，按 F8 或同时按下左右摇杆进入试炼场。",
            "在鎮中長椅旁或坐下時，按 F8 或同時按下左右搖桿進入試煉場。",
            "At the town bench, press F8 or click both sticks to enter the arena.",
            "Drücke an der Bank im Ort F8 oder beide Sticks, um die Arena zu betreten.",
            "En el banco del pueblo, pulsa F8 o ambos sticks para entrar en la arena.",
            "Au banc du village, appuyez sur F8 ou sur les deux sticks pour entrer dans l’arène.",
            "Alla panchina in paese, premi F8 o entrambe le levette per entrare nell’arena.",
            "街のベンチで F8 または左右のスティックを同時に押すと試練場に入れる。",
            "마을 벤치에서 F8 또는 양쪽 스틱을 동시에 눌러 투기장에 입장하세요.",
            "No banco da vila, pressione F8 ou os dois analógicos para entrar na arena.",
            "У городской скамьи нажмите F8 или оба стика, чтобы войти на арену.");
        internal static string Locked => Pick(
            "请向左前往愿望板，接受「余响之约」",
            "請向左前往願望板，接受「餘響之約」",
            "Visit the Wishwall to the left · A Toll for Echoes",
            "Zur Wunschtafel links · Ruf der Echos",
            "Tablón de la izquierda · Ecos de antaño",
            "Mur des souhaits à gauche · Le prix des échos",
            "Bacheca a sinistra · Echi del passato",
            "左の願いの掲示板で「残響の誓い」を受けよう",
            "왼쪽 소원 게시판 · 메아리의 서약",
            "Quadro à esquerda · Ecos do passado",
            "Доска желаний слева · Зов эха");
        internal static string Welcome => Pick(
            "余响已唤醒 · 向右前往长椅",
            "餘響已喚醒 · 向右前往長椅",
            "Echoes awaken · Go right to the bench",
            "Das Echo erwacht · Zur Bank rechts",
            "Los ecos despiertan · Banco a la derecha",
            "Les échos s’éveillent · Banc à droite",
            "Gli echi si destano · Panchina a destra",
            "残響が目覚めた · 右のベンチへ",
            "메아리가 깨어납니다 · 오른쪽 벤치로",
            "Os ecos despertam · Banco à direita",
            "Эхо пробудилось · Скамья справа");
        internal static string Enter => Pick(
            "进入钟心试炼场", "進入鐘心試煉場", "Enter arena", "Arena betreten", "Entrar en la arena", "Entrer dans l’arène", "Entra nell’arena", "試練場に入る", "투기장 입장", "Entrar na arena", "На арену");
        internal static string Act => Pick(
            "第{0}幕", "第{0}幕", "Act {0}", "Akt {0}", "Acto {0}", "Acte {0}", "Atto {0}", "第{0}幕", "{0}막", "Ato {0}", "Акт {0}");
        internal static string Bay => Pick(
            "海湾", "海灣", "Bay", "Bucht", "Bahía", "Baie", "Baia", "湾", "만", "Baía", "Бухта");
        internal static string Wins => Pick(
            "已胜", "已勝", "Wins", "Siege", "Victorias", "Victoires", "Vittorie", "勝利", "승리", "Vitórias", "Победы");
        internal static string All => Pick(
            "四锁", "四鎖", "All four", "Alle vier", "Cuatro", "Les quatre", "Quattro", "四封印", "네 봉인", "Quatro", "Все четыре");
        internal static string Back => Pick(
            "返回", "返回", "Back", "Zurück", "Volver", "Retour", "Indietro", "戻る", "뒤로", "Voltar", "Назад");
        internal static string Prev => Pick(
            "上一页", "上一頁", "Previous", "Zurück", "Anterior", "Précédente", "Indietro", "前のページ", "이전", "Anterior", "Назад");
        internal static string Next => Pick(
            "下一页", "下一頁", "Next", "Weiter", "Siguiente", "Suivante", "Avanti", "次のページ", "다음", "Próxima", "Вперёд");
        internal static string Start => Pick(
            "开始挑战", "開始挑戰", "Begin trial", "Prüfung starten", "Iniciar prueba", "Commencer", "Inizia la prova", "挑戦開始", "도전 시작", "Iniciar prova", "Начать бой");
        internal static string Normal => Pick(
            "原难度", "原難度", "Normal", "Normal", "Normal", "Normal", "Normale", "通常", "일반", "Normal", "Обычный бой");
        internal static string Reset => Pick(
            "解除全部", "解除全部", "Clear all", "Alle lösen", "Quitar todo", "Tout retirer", "Rimuovi tutto", "すべて解除", "모두 해제", "Remover tudo", "Снять все");
        internal static string Locks => Pick(
            "锁", "鎖", "Bindings", "Bindungen", "Sellos", "Sceaux", "Sigilli", "封印", "봉인", "Selos", "Печати");
        internal static string Life => Pick(
            "生命锁", "生命鎖", "Shell", "Panzer", "Coraza", "Carapace", "Guscio", "仮面", "가면", "Casca", "Маски");
        internal static string Tools => Pick(
            "护符锁", "護符鎖", "Tools", "Werkzeug", "Herramientas", "Outils", "Strumenti", "道具", "도구", "Ferramentas", "Орудия");
        internal static string Soul => Pick(
            "灵魂锁", "靈魂鎖", "Silk", "Seide", "Seda", "Soie", "Seta", "シルク", "실", "Seda", "Шёлк");
        internal static string Nail => Pick(
            "骨钉锁", "骨釘鎖", "Needle", "Nadel", "Aguja", "Aiguille", "Ago", "針", "바늘", "Agulha", "Игла");
        internal static string MaxHp => Pick(
            "5 面具", "5 面具", "5 masks", "5 Masken", "5 máscaras", "5 masques", "5 maschere", "仮面 5 個", "가면 5개", "5 máscaras", "5 масок");
        internal static string NoTools => Pick(
            "封蓝黄工具", "封藍黃工具", "No blue/yellow", "Blau/Gelb aus", "Sin azul/amarillo", "Sans bleu/jaune", "No blu/giallo", "青・黄を封印", "파랑·노랑 봉인", "Sem azul/amarelo", "Без синих и жёлтых");
        internal static string MaxSilk => Pick(
            "9 格丝", "9 格絲", "9 silk", "9 Seide", "9 de seda", "9 de soie", "9 di seta", "シルク 9", "실 9칸", "9 de seda", "9 шёлка");
        internal static string Damage => Pick(
            "针伤 5", "針傷 5", "5 damage", "5 Schaden", "5 de daño", "5 dégâts", "5 danni", "威力 5", "피해 5", "5 de dano", "Урон 5");
        internal static string Hp => Pick(
            "生命", "生命", "HP", "LP", "Vida", "Vie", "Vita", "体力", "체력", "Vida", "Здоровье");
        internal static string Silk => Pick(
            "丝", "絲", "Silk", "Seide", "Seda", "Soie", "Seta", "シルク", "실", "Seda", "Шёлк");
        internal static string Hits => Pick(
            "受击", "受擊", "Hits", "Treffer", "Golpes", "Coups reçus", "Colpi subiti", "被弾", "피격", "Golpes", "Попадания");
        internal static string Win => Pick(
            "挑战成功", "挑戰成功", "Victory", "Sieg", "Victoria", "Victoire", "Vittoria", "勝利", "승리", "Vitória", "Победа");
        internal static string Lose => Pick(
            "挑战失败", "挑戰失敗", "Defeat", "Niederlage", "Derrota", "Défaite", "Sconfitta", "敗北", "패배", "Derrota", "Поражение");
        internal static string Abort => Pick(
            "已中止", "已中止", "Trial ended", "Abgebrochen", "Prueba finalizada", "Épreuve annulée", "Prova annullata", "中断", "도전 중단", "Prova encerrada", "Бой прерван");
        internal static string Exit => Pick(
            "已离开战场", "已離開戰場", "Left arena", "Arena verlassen", "Fuera de la arena", "Arène quittée", "Arena lasciata", "場外", "투기장 이탈", "Saiu da arena", "Вы покинули арену");
        internal static string Twin => Pick(
            "双生", "雙生", "Twins", "Zwillinge", "Gemelas", "Jumelles", "Gemelle", "双子", "쌍둥이", "Gêmeas", "Двойня");
        internal static string Raid => Pick(
            "袭镇", "襲鎮", "Raid", "Überfall", "Asalto", "Assaut", "Assalto", "襲撃", "습격", "Invasão", "Налёт");
        internal static string Final => Pick(
            "决战", "決戰", "Final duel", "Finale", "Duelo final", "Duel final", "Duello finale", "決戦", "결전", "Duelo final", "Финал");
        internal static string Cursed => Pick(
            "诅咒状态", "詛咒狀態", "Cursed", "Verflucht", "Maldición", "Malédiction", "Maledizione", "呪い", "저주", "Maldição", "Проклятие");
        internal static string Bare => Pick(
            "无披风状态", "無披風狀態", "Cloakless", "Ohne Umhang", "Sin capa", "Sans cape", "Senza mantello", "外套なし", "망토 없음", "Sem manto", "Без плаща");
        internal static string ReadError => Pick(
            "试炼记录读取失败，本次记录仅在游戏内保留",
            "試煉紀錄讀取失敗，本次紀錄僅在遊戲內保留",
            "Cannot read records · Session only",
            "Lesefehler · Nur für diese Sitzung",
            "Error de lectura · Solo esta sesión",
            "Lecture impossible · Session en cours uniquement",
            "Lettura fallita · Solo questa sessione",
            "記録を読めません · 今回のみ保持",
            "기록 읽기 실패 · 이번 게임만 유지",
            "Falha de leitura · Apenas nesta sessão",
            "Ошибка чтения · Только текущий сеанс");
        internal static string WriteError => Pick(
            "试炼记录写入失败，本次记录暂存在内存",
            "試煉紀錄寫入失敗，本次紀錄暫存在記憶體",
            "Cannot save records · Session only",
            "Speicherfehler · Nur für diese Sitzung",
            "Error al guardar · Solo esta sesión",
            "Enregistrement impossible · Session en cours uniquement",
            "Salvataggio fallito · Solo questa sessione",
            "記録を保存できません · 今回のみ保持",
            "기록 저장 실패 · 이번 게임만 유지",
            "Falha ao salvar · Apenas nesta sessão",
            "Ошибка записи · Только текущий сеанс");

        internal static string Chapter(int act) => act == 4 ? Bay :
            string.Format(Act, Code is LanguageCode.ZH or LanguageCode.ZH_TW ? "一二三"[act - 1].ToString() : act.ToString());
        internal static string Result(string result) => result switch
        {
            "挑战成功" => Win, "挑战失败" => Lose, "已中止" => Abort, "已离开战场" => Exit, _ => result
        };

        static string Clean(string value) => value.Replace("<br>", " ").Replace("<br/>", " ")
            .Replace("\n", " ").Replace("\r", "").Trim();
        internal static string Opponent(string key, string area)
        {
            string name = Clean(Language.Get("NAME_" + key, "Journal"));
            if (key == "CORAL_CONCH_DRILLER" || key == "SETH")
            {
                var title = (key == "SETH" ? "SETH" : "DRILLER_SOLO") + "_SUPER";
                if (Language.Has(title, "Titles"))
                    name = (Clean(Language.Get(title, "Titles")) + " " + name).Trim();
            }
            if (area == null) return name;
            var variant = area switch
            {
                "Twins" => Twin, "Raid" => Raid, "Final" => Final,
                _ => Clean(Language.Get(area + "_MAIN", "Titles"))
            };
            return name + " · " + variant;
        }
    }
}
