using System;
using Terraria.ModLoader;

namespace SerousCommonLib.API {
	/// <summary>
	/// A simple class for loading and unloading edits
	/// </summary>
	public abstract class Edit : ILoadable {
		#pragma warning disable CS1591
		private bool _loaded;

		public void Load(Mod mod) {
			try {
				LoadEdits();
				_loaded = true;
			} catch (MissingMethodException ex) {
				_loaded = false;
				mod.Logger.Warn($"Skipping edit {GetType().FullName} due to API mismatch: {ex.Message}");
			}
		}

		public abstract void LoadEdits();

		public void Unload() {
			if (!_loaded)
				return;

			UnloadEdits();
		}

		public abstract void UnloadEdits();
	}
}
