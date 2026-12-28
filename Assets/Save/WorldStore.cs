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
        static Campaign Read(string path)
        {
            var game=JsonUtility.FromJson<Campaign>(File.ReadAllText(path));
            if(game!=null&&game.version>3)
                throw new System.NotSupportedException("This slot belongs to a newer game version. Its files are unchanged.");
            game?.Upgrade();
            if(game==null||!game.Valid())throw new InvalidDataException("This save needs recovery.");
            return game;
        }

        public Campaign Load(string path)
        {
            if(!File.Exists(path)&&!File.Exists(path+".bak")){
                if(!File.Exists(path+".new"))return new Campaign{seed=1+(System.Guid.NewGuid().GetHashCode()&0x3fffffff)%990000};
                var pending=Read(path+".new");
                File.Move(path+".new",path);
                return pending;
            }
            try{return Read(path);}
            catch(System.Exception e) when (e is FileNotFoundException || e is System.ArgumentException || e is InvalidDataException)
            {
                if(!File.Exists(path+".bak"))throw;
                var restored=Read(path+".bak");
                File.Copy(path+".bak",path+".restore",true);
                if(File.Exists(path))File.Replace(path+".restore",path,path+".damaged."+System.DateTime.UtcNow.Ticks);
                else File.Move(path+".restore",path);
                return restored;
            }
        }

        public void Commit(string path,Campaign campaign)
        {
            if(campaign==null||!campaign.Valid())throw new InvalidDataException("Save failed validation. Existing saves are unchanged.");
            using(var file=new FileStream(path+".new",FileMode.Create,FileAccess.Write,FileShare.None)){
                var bytes=System.Text.Encoding.UTF8.GetBytes(JsonUtility.ToJson(campaign));
                file.Write(bytes,0,bytes.Length);
                file.Flush(true);
            }
            Read(path+".new");
            if(File.Exists(path))File.Replace(path+".new",path,path+".bak");
            else File.Move(path+".new",path);
        }
    }
}
