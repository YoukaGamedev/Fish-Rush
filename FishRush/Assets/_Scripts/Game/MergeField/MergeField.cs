using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class MergeField : MonoSingleton<MergeField>
{
    [SerializeField] private List<Place> places;
    [SerializeField] private List<MergeFish> charactersToSpawn;
    [SerializeField] private List<MergeFish> characters;
    [SerializeField] private MergeFish topFish;
    [SerializeField] private Transform topPlatform;
    
    private void Start()
    {
        InitCharacters();
        SpawnTopFish(SLS.Data.Game.MaxFishLevel.Value);
    }

    private void InitCharacters()
    {
        for (int i = 0; i < SLS.Data.Game.FishCount.Value; i++)
        {
            var c = Instantiate(charactersToSpawn[SLS.Data.Game.fishes[i].FishLv.Value]);
            c.transform.localEulerAngles = Vector3.up * 43.6f;
            c.transform.DOScale(Vector3.one, 0.2f);
            c.transform.SetParent(places[i].transform);
            CheckAdd(c);
            places[i].Spawn(c);
        }
    }

    public bool CheckPlaces()
    {
        for (int i = 0; i < places.Count; i++)
            if (places[i].empty) return true;

        return false;
    }

    public void AddCharacter(int lv)
    {
        for (int i = 0; i < places.Count; i++)
        {
            if (places[i].empty)
            {
                SLS.Data.Game.FishCount.Value++;
                MergeFish character = Instantiate(charactersToSpawn[lv]);
                character.transform.localEulerAngles = Vector3.up * 43.6f;
                character.transform.DOScale(Vector3.one, 0.2f);
                character.transform.SetParent(places[i].transform);
                places[i].Spawn(character);
                CheckAdd(character);
                return;
            }
        }
    }

    private void Update()
    {
        RemoveNull();
        SetGuysData();
        CheckPlace();
    }

    private void CheckAdd(MergeFish character)
    {
        characters.Add(character);
    }

    private void RemoveNull()
    {
        characters.RemoveAll(x => x == null);
    }

    private void SetGuysData()
    {
        for (int i = 0; i < characters.Count; i++)
            SLS.Data.Game.fishes[i].FishLv.Value = characters[i].level;
    }

    public void Merge(Place place, int lv)
    {
        SLS.Data.Game.FishCount.Value -= 1;
        int id = SLS.Data.Game.FishCount.Value - 1;
        SLS.Data.Game.fishes[id].FishLv.Value++;


        MergeFish character = Instantiate(charactersToSpawn[lv]);
        character.transform.localEulerAngles = Vector3.up * 43.6f;
        character.transform.DOScale(Vector3.one, 0.2f);
        character.transform.SetParent(place.transform);
        CheckAdd(character);
        place.Spawn(character);

        var max = SLS.Data.Game.MaxFishLevel.Value;
        max--;
        if (lv > max)
        {
            var newLv = lv++;
            SLS.Data.Game.MaxFishLevel.Value++;
            SpawnTopFish(SLS.Data.Game.MaxFishLevel.Value);
        }
    }

    private void SpawnTopFish(int lv)
    {
        lv--;
        if (topFish)
            Destroy(topFish.gameObject);
        MergeFish character = Instantiate(charactersToSpawn[lv]);
        Destroy(character.GetComponent<DragAndDrop>());
        character.transform.localEulerAngles = Vector3.up * 43.6f;
        character.transform.DOScale(Vector3.one, 0.2f);
        character.transform.SetParent(topPlatform.transform);
        character.transform.localPosition = new Vector3(0, 4f, 0);
        topFish = character;
    }

    private void CheckPlace()
    {
        for (int i = 0; i < places.Count; i++)
            if (places[i].transform.childCount < 1) places[i].empty = true;
    }
}
