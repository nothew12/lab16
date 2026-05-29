using System;

namespace Lab16_Variant12
{
    /// <summary>
    /// Клас Time — представляє час (години, хвилини, секунди).
    /// Містить 3 конструктори, властивості, статичні члени,
    /// перевантаження методів та деконструктор.
    /// </summary>
    public class TimeClass
    {
        // ── Приватні поля ────────────────────────────────────────
        private int _hours;
        private int _minutes;
        private int _seconds;

        // ── Статичні поля ────────────────────────────────────────
        private static int _objectCount = 0;

        // ════════════════════════════════════════════════════════
        // КОНСТРУКТОРИ
        // ════════════════════════════════════════════════════════

        /// <summary>Конструктор 1 — час 00:00:00</summary>
        public TimeClass()
        {
            _hours   = 0;
            _minutes = 0;
            _seconds = 0;
            _objectCount++;
        }

        /// <summary>Конструктор 2 — задаємо тільки години та хвилини</summary>
        public TimeClass(int hours, int minutes) : this(hours, minutes, 0) { }

        /// <summary>Конструктор 3 — задаємо години, хвилини та секунди</summary>
        public TimeClass(int hours, int minutes, int seconds)
        {
            Hours   = hours;    // через властивості (з валідацією)
            Minutes = minutes;
            Seconds = seconds;
            _objectCount++;
        }

        // ════════════════════════════════════════════════════════
        // ВЛАСТИВОСТІ
        // ════════════════════════════════════════════════════════

        public int Hours
        {
            get => _hours;
            set
            {
                if (value < 0 || value > 23)
                    throw new ArgumentOutOfRangeException(nameof(Hours),
                        "Години мають бути від 0 до 23.");
                _hours = value;
            }
        }

        public int Minutes
        {
            get => _minutes;
            set
            {
                if (value < 0 || value > 59)
                    throw new ArgumentOutOfRangeException(nameof(Minutes),
                        "Хвилини мають бути від 0 до 59.");
                _minutes = value;
            }
        }

        public int Seconds
        {
            get => _seconds;
            set
            {
                if (value < 0 || value > 59)
                    throw new ArgumentOutOfRangeException(nameof(Seconds),
                        "Секунди мають бути від 0 до 59.");
                _seconds = value;
            }
        }

        /// <summary>Загальна кількість секунд від початку доби (обчислювана)</summary>
        public int TotalSeconds => _hours * 3600 + _minutes * 60 + _seconds;

        /// <summary>Статична властивість — лічильник створених об'єктів</summary>
        public static int ObjectCount => _objectCount;

        // ════════════════════════════════════════════════════════
        // МЕТОДИ
        // ════════════════════════════════════════════════════════

        /// <summary>Додати секунди (перевантаження 1)</summary>
        public TimeClass Add(int seconds)
        {
            int total = TotalSeconds + seconds;
            total = ((total % 86400) + 86400) % 86400; // 86400 = 24*60*60
            return FromSeconds(total);
        }

        /// <summary>Додати інший об'єкт TimeClass (перевантаження 2)</summary>
        public TimeClass Add(TimeClass other)
        {
            return Add(other.TotalSeconds);
        }

        /// <summary>Додати окремо години, хвилини, секунди (перевантаження 3)</summary>
        public TimeClass Add(int hours, int minutes, int seconds)
        {
            return Add(hours * 3600 + minutes * 60 + seconds);
        }

        /// <summary>Різниця між двома часовими мітками (у секундах)</summary>
        public int Subtract(TimeClass other)
        {
            return Math.Abs(TotalSeconds - other.TotalSeconds);
        }

        /// <summary>Порівняти два моменти часу</summary>
        public int CompareTo(TimeClass other)
        {
            return TotalSeconds.CompareTo(other.TotalSeconds);
        }

        /// <summary>Чи рівні два моменти часу</summary>
        public bool Equals(TimeClass other)
        {
            if (other is null) return false;
            return TotalSeconds == other.TotalSeconds;
        }

        /// <summary>Отримати поточний системний час</summary>
        public static TimeClass Now()
        {
            var now = DateTime.Now;
            return new TimeClass(now.Hour, now.Minute, now.Second);
        }

        /// <summary>Створити TimeClass із загальної кількості секунд</summary>
        public static TimeClass FromSeconds(int totalSeconds)
        {
            totalSeconds = ((totalSeconds % 86400) + 86400) % 86400;
            int h = totalSeconds / 3600;
            int m = (totalSeconds % 3600) / 60;
            int s = totalSeconds % 60;
            return new TimeClass(h, m, s);
        }

        /// <summary>Деконструктор</summary>
        public void Deconstruct(out int hours, out int minutes, out int seconds)
        {
            hours   = _hours;
            minutes = _minutes;
            seconds = _seconds;
        }

        /// <summary>Рядкове представлення часу</summary>
        public override string ToString()
            => $"{_hours:D2}:{_minutes:D2}:{_seconds:D2}";

        /// <summary>Форматований рядок з підписами</summary>
        public string ToLongString()
            => $"{_hours} год. {_minutes} хв. {_seconds} с.";
    }
}
