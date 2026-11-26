using PlayerState;
using Unity.Mathematics;
using UnityEngine;

namespace HealthBars.Utilities {
	public static class EntityMonoUtils {
		public static Vector3 GetBottom(EntityMonoBehaviour entityMono) {
			var bottom = Vector3.up * 0.5f;
			var objectInfo = entityMono.objectInfo;

			if (objectInfo.centerIsAtEntityPosition)
				return bottom;

			EntityUtility.GetPrefabSizeAndOffset(entityMono.entity, objectInfo, out var size, out var offset);
			var vector2Int = size - offset;
			if (vector2Int.x > 1)
				bottom.x += (vector2Int.x - 1) / 2f;
			
			return bottom;
		}

		public static bool IsHidden(EntityMonoBehaviour entityMono) {
			if (entityMono.isHidden || (entityMono.XScaler != null && !entityMono.XScaler.gameObject.activeSelf))
				return true;

			if (EntityUtility.TryGetComponentData<PlayerStateCD>(entityMono.entity, entityMono.world, out var playerStateCD) && PlayerController.IsDyingOrDead(playerStateCD))
				return true;

			return false;
		}
		
		public static bool TryGetNormalizedHealth(EntityMonoBehaviour entityMono, out float health) {
			health = 0f;
			if (!EntityUtility.TryGetComponentData<HealthCD>(entityMono.entity, entityMono.world, out var healthCD))
				return false;

			var currentHealth = entityMono.GetCurrentHealth(in healthCD);
			var maxHealth = entityMono.GetMaxHealth();

			health = math.clamp(currentHealth / (float) maxHealth, 0f, 1f);
			return true;
		}

		public static bool TryGetNormalizedMana(EntityMonoBehaviour entityMono, out float mana) {
			mana = 0f;
			if (!EntityUtility.TryGetComponentData<ManaCD>(entityMono.entity, entityMono.world, out var manaCD))
				return false;

			mana = math.clamp(manaCD.mana / (float) manaCD.maxMana, 0f, 1f);
			return true;
		}
		
		public static bool TryGetNormalizedShield(EntityMonoBehaviour entityMono, out float shield) {
			shield = 0f;
			
			if (!EntityUtility.TryGetComponentData<HealthCD>(entityMono.entity, entityMono.world, out var healthCD))
				return false;

			if (!EntityUtility.TryGetComponentData<EnemyActAsDestructibleCD>(entityMono.entity, entityMono.world, out var enemyActAsDestructibleCD))
				return false;

			var num = (int) (enemyActAsDestructibleCD.healthThreshold * healthCD.maxHealth);
			var num2 = healthCD.maxHealth - num;
			var num3 = (float) (healthCD.health - num) / num2;

			shield = math.clamp(num3, 0f, 1f);
			return true;
		}
		
		public static bool IsHiddenInsideWalls(EntityMonoBehaviour entityMono) {
			return entityMono is WormSegment or OreBoulder;
		}

		public static bool IsImmuneToDamage(EntityMonoBehaviour entityMono) {
			if (EntityUtility.TryGetComponentData<ImmuneToDamageCD>(entityMono.entity, entityMono.world, out var immuneToDamageCD) && immuneToDamageCD.Value == ImmuneToDamageState.Immune)
				return true;

			if (TryGetNormalizedShield(entityMono, out var shield) && shield > 0f)
				return true;

			return false;
		}
	}
}