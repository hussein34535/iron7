using System;
using System.Collections.Generic;
using System.Reflection;

public class CardItem
{
	public const int DEFAULT_LEVEL = 1;

	public const float DEFAULT_DROP_RATE = 0f;

	public const int DEFAULT_DROP_LEVEL = 1;

	public const int DEFAULT_STATIC_DROP_WEIGHT = 0;

	public const float DEFAULT_COIN_DROP_RATE = 0f;

	public const int DEFAULT_COIN_REWARD = 0;

	public CardForm Form;

	public int Level;

	public List<int> membership;

	public int ATK
	{
		get
		{
			return (Form != null) ? (Level * Form.BaseATK) : 0;
		}
	}

	public int DEF
	{
		get
		{
			return (Form != null) ? (Level * Form.BaseDEF) : 0;
		}
	}

	public int Val1
	{
		get
		{
			return (Form != null) ? (Level * Form.BaseVal1) : 0;
		}
	}

	public int Val2
	{
		get
		{
			return (Form != null) ? (Level * Form.BaseVal2) : 0;
		}
	}

	public int SalePrice
	{
		get
		{
			return (Form != null) ? (Level * Form.BaseSalePrice) : 0;
		}
	}

	public string Description
	{
		get
		{
			if (Form == null || Form.RawDescription == null)
			{
				return string.Empty;
			}
			return Form.RawDescription.Replace("<val1>", Val1.ToString()).Replace("<val2>", Val2.ToString());
		}
	}

	public float DropRate { get; set; }

	public int DropLevel { get; set; }

	public int StaticDropWeight { get; set; }

	public float CoinDropRate { get; set; }

	public int CoinReward { get; set; }

	public bool IsNew { get; set; }

	public CardItem(CardForm frm, int lvl = 1, bool isnew = true)
	{
		Form = frm;
		Level = lvl;
		IsNew = isnew;
		DropRate = 0f;
		DropLevel = 1;
		StaticDropWeight = 0;
		CoinDropRate = 0f;
		CoinReward = 0;
	}

	public int EvaluateLanePlacement(PlayerType player, Lane lane)
	{
		Type scriptClass = Form.GetScriptClass();
		MethodInfo method = scriptClass.GetMethod("EvaluateLanePlacement", BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
		return (int)method.Invoke(null, new object[3] { player, lane, this });
	}
}
