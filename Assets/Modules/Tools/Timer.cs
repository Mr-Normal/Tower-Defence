using UnityEngine;

public class Timer
{
    /// <summary>
    /// Âðåìÿ êîãäà òàéìåð èñòå÷åò, èçìåðÿåòñÿ â ñåêóíäàõ ñ ìîìåíòà ñòàðòà ïðèëîæåíèÿ 
    /// </summary>
    public float expiredTimeInSeconds;
    /// <summary>
    /// Êîëè÷åñòâî ñåêóíä ñ ìîìåíòà ñòàðòà òàéìåðà, êîãäà âðåìÿ èñòå÷åò
    /// </summary>
    public float secondsToExpire;

    public Timer(float SecondsToExpire)
    {
        this.secondsToExpire = SecondsToExpire;
    }

    public Timer(Timer timer)
    {
        expiredTimeInSeconds = timer.expiredTimeInSeconds;
        secondsToExpire = timer.secondsToExpire;
    }

    public bool IsFinished
    {
        get { return Time.time >= expiredTimeInSeconds; }
    }

    public Timer Start()
    {
        expiredTimeInSeconds = Time.time + secondsToExpire;
        return this;
    }

    /// <summary>
    /// Показывает процент оставшегося времени до истечения таймера
    /// </summary>
    /// <returns> Возвращает от 0 до 1, где 1 = 100% - таймер только стартовал</returns>
    public float GetNormalizedTimeRemaining()
    {
        float secondsRemain = Mathf.Max(0, expiredTimeInSeconds - Time.time);
        return secondsRemain / secondsToExpire;
    }
    /// <summary>
    /// Возвращает количество оставшихся секунд до истечения таймера
    /// </summary>
    /// <returns>Не может быть меньше 0</returns>
    public float GetSeondsRemaining()
    {
        return Mathf.Max(0, expiredTimeInSeconds - Time.time);
    }
}
