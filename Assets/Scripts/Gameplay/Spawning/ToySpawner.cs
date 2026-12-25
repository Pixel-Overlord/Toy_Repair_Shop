using System;
using System.Collections.Generic;
using ToyRepairShop.Data.ScriptableObjects;
using ToyRepairShop.Gameplay.Factories;
using ToyRepairShop.Gameplay.Models;
using ToyRepairShop.Gameplay.Repositories;
using UnityEngine;

namespace ToyRepairShop.Gameplay.Spawning
{
    /// <summary>
    /// Spawns one runtime Toy at a time from data. Only ever holds a
    /// single active Toy; Spawn()/SpawnRandom(level) are the seam a future
    /// object pool or multi-toy queue would sit behind - callers would
    /// not need to change.
    /// </summary>
    public sealed class ToySpawner : MonoBehaviour
    {
        [SerializeField, Tooltip("Catalogue of every toy in the game.")]
        private ToyDatabase _toyDatabase;

        [SerializeField, Tooltip("Default toy ID used by Spawn() with no argument.")]
        private string _toyIdToSpawn = "toy_broken_teddy";

        /// <summary>Raised after a toy is successfully spawned.</summary>
        public event Action<Toy> ToySpawned;

        public Toy CurrentToy { get; private set; }

        private IToyRepository _repository;
        private ToyFactory _factory;

        private void Awake()
        {
            _repository = new ToyRepository(_toyDatabase);
            _factory = new ToyFactory();
        }

        /// <summary>Spawns the configured default toy. Returns null if its data can't be found.</summary>
        public Toy Spawn()
        {
            return Spawn(_toyIdToSpawn);
        }

        /// <summary>Spawns the toy with the given ID and raises ToySpawned. Returns null if its data can't be found.</summary>
        public Toy Spawn(string toyId)
        {
            ToyData data = _repository.GetById(toyId);
            if (data == null)
            {
                Debug.LogWarning($"ToySpawner: no ToyData found for id '{toyId}'.", this);
                return null;
            }

            return SpawnFromData(data);
        }

        /// <summary>Spawns a uniformly random toy unlocked at playerLevel. Returns null if there is none.</summary>
        public Toy SpawnRandom(int playerLevel)
        {
            ToyData data = _repository.GetRandomUnlocked(playerLevel);
            if (data == null)
            {
                Debug.LogWarning("ToySpawner: no unlocked toys, nothing to spawn.", this);
                return null;
            }

            return SpawnFromData(data);
        }

        /// <summary>Comma-separated names of toys that unlock going from oldLevel to newLevel, or empty.</summary>
        public string GetNewlyUnlockedNames(int oldLevel, int newLevel)
        {
            var names = new List<string>();
            foreach (ToyData data in _repository.GetAllUnlocked(newLevel))
            {
                if (data.UnlockLevel > oldLevel)
                {
                    names.Add(data.ToyName);
                }
            }

            return string.Join(", ", names);
        }

        private Toy SpawnFromData(ToyData data)
        {
            CurrentToy = _factory.Create(data);
            ToySpawned?.Invoke(CurrentToy);
            return CurrentToy;
        }
    }
}
