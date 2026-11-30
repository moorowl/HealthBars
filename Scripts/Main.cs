using System;
using System.Collections.Generic;
using System.Linq;
using HealthBars.ResourceBars;
using PugMod;
using UnityEngine;
using Object = UnityEngine.Object;

namespace HealthBars {
	public class Main : IMod {
		public static string Version { get; private set; }
		public static string InternalName { get; private set; }
		public static string DisplayName { get; private set; }
		
		internal static AssetBundle AssetBundle { get; private set; }
		internal static ResourceBar ResourceBarPrefab { get; private set; }
		
		internal static List<Resource> Resources { get; private set; }
		internal static Dictionary<int, Resource> ResourceById { get; private set; }

		public void EarlyInit() {
			var loadedMod = API.ModLoader.LoadedMods.First(modInfo => modInfo.Handlers.Contains(this));
			var loadedModMetadata = loadedMod.Metadata;
		
			Version = loadedModMetadata.version;
			InternalName = loadedModMetadata.name;
			DisplayName = loadedModMetadata.displayName;
			if (string.IsNullOrWhiteSpace(DisplayName)) DisplayName = InternalName;

			AssetBundle = loadedMod.AssetBundles[0];
			
			Debug.Log($"[{DisplayName}]: Mod version: {Version}");

			Options.Instance.Init();
			InitResourceLookups();
		}

		public void Init() { }

		public void Shutdown() { }

		public void ModObjectLoaded(Object obj) {
			if (obj is GameObject gameObject && gameObject.TryGetComponent<ResourceBar>(out var resourceBar))
				ResourceBarPrefab = resourceBar;
		}

		public void Update() {
			Options.Instance.Update();
		}
		
		private static void InitResourceLookups() {
			Resources = new List<Resource>();
			ResourceById = new Dictionary<int, Resource>();

			// The modId parameter of GetTypes currently does nothing. This might change in the future?
			foreach (var type in API.Reflection.GetTypes(0)) {
				if (!type.IsAbstract && typeof(Resource).IsAssignableFrom(type)) {
					var resource = (Resource) Activator.CreateInstance(type);
					resource.Id = ResourceById.Count;
					
					Resources.Add(resource);
					ResourceById.TryAdd(resource.Id, resource);

					Debug.Log($"[{DisplayName}]: Added resource {resource.Id} {resource.GetType().GetNameChecked()}");
				}
			}
		}
	}
}