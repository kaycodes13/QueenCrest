using QueenCrest.Components;
using System.Linq;
using UnityEngine;
using static QueenCrest.QueenCrestPlugin;

namespace QueenCrest.Patches;

internal static class Moveset {

	static GameObject? animLibObj = null;

	internal static void OnInit() {
		// Copy Witch charged slash config & Hornet's animations for the move.
		// The rest of Hunter's config is provided by default by Needleforge.
		var witchConfig = ToolItemManager.GetCrestByName("Witch").HeroConfig;
		YenCrest.Moveset.HeroConfig!.SetChargedSlashFields(
			chain: witchConfig.chargeSlashChain,
			lungeSpeed: witchConfig.chargeSlashLungeSpeed,
			lungeDeceleration: witchConfig.chargeSlashLungeDeceleration,
			recoils: witchConfig.chargeSlashRecoils
		);
		YenCrest.Moveset.HeroConfig!.heroAnimOverrideLib = GetOrCreateAnimationLibrary();

		// Make sure down/dash attacks are green.
		YenCrest.Moveset.DownSlash!.Color = AttackColor;
		YenCrest.Moveset.DashSlash!.SetColor(AttackColor);

		// Make sure charged attack is green.
		// Needleforge 0.10.0 doesn't provide a proxy for copied
		// charged attacks so we have to get hacky about it. :/
		var tinter = YenCrest.Moveset.ConfigGroup!.ChargeSlash.AddComponent<TintRendererGroupConditionally>();
		tinter.Condition = () => {
			// Until the gamelibs update for Sea of Sorrow, reflection needed; TC made breaking changes.
			var getCurrentElement = typeof(HeroNailImbuement).GetMethod("GetCurrentElement");
			if (getCurrentElement == null)
				return false;
			var elt = (NailElements)getCurrentElement.Invoke(HeroController.instance.NailImbuement, [true]);
			return elt == NailElements.None;
		};
		tinter.Color = AttackColor;
	}

	/// <summary>
	/// Returns an animation library containing only Witch crest's charged slash
	/// animations, both the Hornet overrides and the effect swooshes.
	/// If the library hasn't been created yet it will be created by this method.
	/// </summary>
	static tk2dSpriteAnimation GetOrCreateAnimationLibrary() {
		if (animLibObj)
			return animLibObj.GetComponent<tk2dSpriteAnimation>();

		HeroController hc = HeroController.instance;
		tk2dSpriteAnimation
			witch = hc.configs.First(c => c.Config.name == "Whip").Config.heroAnimOverrideLib;

		animLibObj = new GameObject($"{YenId}_AnimLib") {
			hideFlags = HideFlags.HideAndDontSave
		};
		Object.DontDestroyOnLoad(animLibObj);
		var animLib = animLibObj.AddComponent<tk2dSpriteAnimation>();
		animLib.clips = [
			.. witch.clips.Where(x => x.name.Contains("Charged"))
		];
		animLib.isValid = false;
		animLib.ValidateLookup();
		return animLib;
	}

}
