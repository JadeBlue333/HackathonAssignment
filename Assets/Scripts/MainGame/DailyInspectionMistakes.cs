using System;
using System.Collections.Generic;

// Numeric values are indices in the daily save snapshot. Append new criteria at the end.
public enum InspectionCriterion
{
    BoxDamage = 0,
    TapeSeal = 1,
    SealedBox = 2,
    MissingFront = 3,
    MissingRear = 4,
    MissingBoth = 5,
    MissingPropeller = 6,
    PropellerNumber = 7,
    PropellerColor = 8,
    MotorStain = 9,
    Grade = 10
}

public sealed class DailyInspectionMistakes
{
    private readonly int[] counts = new int[Enum.GetValues(typeof(InspectionCriterion)).Length];

    public void Record(HashSet<InspectionCriterion> criteria)
    {
        if (criteria.Count == 0)
        {
            counts[(int)InspectionCriterion.Grade]++;
            return;
        }

        foreach (InspectionCriterion criterion in criteria)
            counts[(int)criterion]++;
    }

    public bool TryGetMostFrequent(out InspectionCriterion criterion, out int count)
    {
        criterion = default;
        count = 0;
        for (int i = 0; i < counts.Length; i++)
        {
            if (counts[i] > count)
            {
                count = counts[i];
                criterion = (InspectionCriterion)i;
            }
        }
        return count > 0;
    }

    public void Clear() => Array.Clear(counts, 0, counts.Length);

    public int[] Capture() => (int[])counts.Clone();

    public void Restore(int[] saved)
    {
        Clear();
        if (saved != null)
            Array.Copy(saved, counts, Math.Min(saved.Length, counts.Length));
    }

    public static string BoxStainReason(bool english)
    {
        return english
            ? "A stain on the outside means the box must be opened, even if the seal is intact."
            : "봉인이 온전해도 상자 겉면에 얼룩이 있으면 개봉해야 합니다.";
    }

    public static string GetLabel(InspectionCriterion criterion, bool english)
    {
        switch (criterion)
        {
            case InspectionCriterion.BoxDamage: return english ? "Box exterior stain" : "상자 겉면 얼룩";
            case InspectionCriterion.TapeSeal: return english ? "Tape seal" : "테이프 개봉 흔적";
            case InspectionCriterion.SealedBox: return english ? "Sealed package" : "미개봉 상자 판정";
            case InspectionCriterion.MissingFront: return english ? "Missing front propeller" : "앞 프로펠러 누락";
            case InspectionCriterion.MissingRear: return english ? "Missing rear propeller" : "뒤 프로펠러 누락";
            case InspectionCriterion.MissingBoth: return english ? "Both propellers missing" : "앞뒤 프로펠러 누락";
            case InspectionCriterion.MissingPropeller: return english ? "Missing propeller" : "프로펠러 누락";
            case InspectionCriterion.PropellerNumber: return english ? "Propeller numbers" : "프로펠러 번호 판정";
            case InspectionCriterion.PropellerColor: return english ? "Propeller colors" : "프로펠러 색상 판정";
            case InspectionCriterion.MotorStain: return english ? "Motor stain" : "모터 얼룩";
            default: return english ? "Motor grade" : "모터 등급 판정";
        }
    }
}
