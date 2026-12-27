using System.IO;
using UnityEngine;

namespace Liminal
{
    public interface IWorldStore
    {
        Campaign Load(string path);
        void Commit(string path,Campaign campaign);
    }

    public sealed class WorldStore : IWorldStore
    {
        public Campaign Load(string path)
        {
            if(!File.Exists(path))return new Campaign();
            var game=JsonUtility.FromJson<Campaign>(File.ReadAllText(path));
            if(game==null||!game.Valid())throw new InvalidDataException("This save needs recovery.");
            return game;
        }

        public void Commit(string path,Campaign campaign)
        {
            File.WriteAllText(path+".new",JsonUtility.ToJson(campaign));
            if(File.Exists(path))File.Replace(path+".new",path,path+".bak");
            else File.Move(path+".new",path);
        }
    }
}
