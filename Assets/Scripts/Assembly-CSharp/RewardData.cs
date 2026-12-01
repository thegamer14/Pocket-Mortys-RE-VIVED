using System;
using System.Collections.Generic;
using SimpleJSON;

public class RewardData
{
	public eRewardType type;

	public string id;

	public float chance;

	public int value;

	public bool swappableForCoin;

	public RewardData(eRewardType type, string id, float chance, int value = 1, bool swappableForCoin = false)
	{
		this.type = type;
		this.id = id;
		this.chance = chance;
		this.value = value;
		this.swappableForCoin = swappableForCoin;
	}

	public static List<RewardData> ParseContent(JSONNode content, bool swappableForCoin = false)
	{
		List<RewardData> list = new List<RewardData>();
		if (content == null)
		{
			return list;
		}
		for (int i = 0; i < content.Count; i++)
		{
			JSONNode e = content[i];
			string text = e["reward"];
			if (string.IsNullOrEmpty(text) || text == "null")
			{
				continue;
			}
			eRewardType eRewardType2;
			try
			{
				eRewardType2 = (eRewardType)Enum.Parse(typeof(eRewardType), text);
			}
			catch (ArgumentException)
			{
				continue;
			}
			string text2 = "";
			int num = e["quantity"].AsInt;
			int num2 = num;
			JSONClass jSONClass = e["parameters"] as JSONClass;
			if (jSONClass != null)
			{
				JSONArray jSONArray = jSONClass["ids"] as JSONArray;
				if (jSONArray != null && jSONArray.Count > 0)
				{
					text2 = jSONArray[0];
				}
				else
				{
					string text3 = jSONClass["type"];
					if (!string.IsNullOrEmpty(text3))
					{
						try
						{
							eItemType itemType = (eItemType)Enum.Parse(typeof(eItemType), text3);
							text2 = ItemDefs.GetRandomBadgeLockedRewardID(itemType, true, true);
						}
						catch (ArgumentException)
						{
						}
					}
				}
				int asInt = jSONClass["level"].AsInt;
				if (asInt > 0)
				{
					num2 = asInt;
				}
			}
			int asInt2 = e["chance"].AsInt;
			float chance = ((asInt2 > 0) ? ((float)asInt2) : 100f);
			list.Add(new RewardData(eRewardType2, text2, chance, num2, swappableForCoin));
		}
		return list;
	}
}
