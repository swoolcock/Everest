using Microsoft.Xna.Framework;
using Monocle;
using System;

namespace Celeste.Mod.Entities {
    /// <summary>
    /// A component that emulates the functionality of <see cref="Trigger"/> on any collidable entity.
    /// </summary>
    [Tracked(true)]
    public class Triggerable : Component {
        /// <summary>
        /// A custom collider to use for the <see cref="Triggerable"/>.
        /// If null, will use the entity's <see cref="Entity.Collider"/> property instead.
        /// </summary>
        public Collider TriggerCollider;

        /// <summary>
        /// Whether the player is currently inside the triggerable entity bounds.
        /// </summary>
        public bool PlayerIsInside { get; private set; }

        /// <summary>
        /// Invoked when the player first enters the triggerable entity.
        /// </summary>
        public Action<Player> OnEnter;

        /// <summary>
        /// Invoked every frame the player remains in the triggerable entity.
        /// </summary>
        public Action<Player> OnStay;

        /// <summary>
        /// Invoked when the player leaves the triggerable entity.
        /// </summary>
        public Action<Player> OnLeave;

        public Triggerable(Collider triggerCollider = null, Action<Player> onEnter = null, Action<Player> onStay = null, Action<Player> onLeave = null)
            : base(false, false) {
            TriggerCollider = triggerCollider;
            OnEnter = onEnter;
            OnStay = onStay;
            OnLeave = onLeave;
        }

        /// <summary>
        /// Called when the player first enters the triggerable entity, invokes <see cref="OnEnter"/>.
        /// </summary>
        /// <param name="player">The current <see cref="Player"/> instance.</param>
        public virtual void InvokeOnEnter(Player player) {
            PlayerIsInside = true;
            OnEnter?.Invoke(player);
        }

        /// <summary>
        /// Called every frame the player remains in the triggerable entity, invokes <see cref="OnStay"/>.
        /// </summary>
        /// <param name="player">The current <see cref="Player"/> instance.</param>
        public virtual void InvokeOnStay(Player player) => OnStay?.Invoke(player);

        /// <summary>
        /// Called when the player leaves the triggerable entity, invokes <see cref="OnLeave"/>.
        /// </summary>
        /// <param name="player">The current <see cref="Player"/> instance.</param>
        public virtual void InvokeOnLeave(Player player) {
            PlayerIsInside = false;
            OnLeave?.Invoke(player);
        }

        /// <summary>
        /// Get the player's position within the triggerable entity as a range from 0-1.
        /// </summary>
        /// <param name="player">The current <see cref="Player"/> instance.</param>
        /// <param name="mode">The mode used to calculate the lerp.</param>
        public float GetPositionLerp(Player player, Trigger.PositionModes mode) {
            Entity owner = Entity;
            Collider oldCollider = owner.Collider;
            Collider newCollider = TriggerCollider ?? oldCollider;
            if (newCollider != oldCollider) owner.Collider = newCollider;

            float lerped = mode switch {
                Trigger.PositionModes.HorizontalCenter => Math.Min(
                    Calc.ClampedMap(player.CenterX, owner.Left, owner.CenterX),
                    Calc.ClampedMap(player.CenterX, owner.Right, owner.CenterX)),
                Trigger.PositionModes.VerticalCenter => Math.Min(
                    Calc.ClampedMap(player.CenterY, owner.Top, owner.CenterY),
                    Calc.ClampedMap(player.CenterY, owner.Bottom, owner.CenterY)),
                Trigger.PositionModes.TopToBottom => Calc.ClampedMap(player.CenterY, owner.Top, owner.Bottom),
                Trigger.PositionModes.BottomToTop => Calc.ClampedMap(player.CenterY, owner.Bottom, owner.Top),
                Trigger.PositionModes.LeftToRight => Calc.ClampedMap(player.CenterX, owner.Left, owner.Right),
                Trigger.PositionModes.RightToLeft => Calc.ClampedMap(player.CenterX, owner.Right, owner.Left),
                _ => 1f
            };

            if (newCollider != oldCollider) owner.Collider = oldCollider;
            return lerped;
        }

        /// <summary>
        /// Checks collision with the player and invokes <see cref="OnEnter"/>/<see cref="OnStay"/>/<see cref="OnLeave"/>
        /// actions if required.
        /// </summary>
        /// <param name="player">The current <see cref="Player"/> instance.</param>
        /// <returns>Whether the player is inside the trigger.</returns>
        public bool Check(Player player) {
            Entity owner = Entity;
            Collider collider = owner.Collider;
            if (TriggerCollider != null) owner.Collider = TriggerCollider;
            bool collides = player.CollideCheck(owner);
            owner.Collider = collider;

            if (collides) {
                if (!PlayerIsInside) InvokeOnEnter(player);
                InvokeOnStay(player);
            } else if (PlayerIsInside) {
                InvokeOnLeave(player);
            }

            return PlayerIsInside;
        }

        public override void DebugRender(Camera camera) {
            base.DebugRender(camera);
            if (TriggerCollider != null) {
                Entity owner = Entity;
                Collider collider = owner.Collider;
                owner.Collider = TriggerCollider;
                owner.Collider.Render(camera, Color.Pink);
                owner.Collider = collider;
            }
        }
    }
}
