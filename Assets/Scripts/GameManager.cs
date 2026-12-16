using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public TMP_Text scoreText;
    static int bank, previous;
    int score, crystals, total, level, lives = 3;
    bool won, paused, loading;
    float flash;
    public bool Stopped => won || paused || loading;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetRun() { bank = previous = 0; }

    readonly PixelWorld world = new PixelWorld();
    void OnDestroy() => world.Clear();

    AudioSource music, effects;
    static bool muted, entering, retry;
    readonly System.Collections.Generic.Dictionary<string, AudioClip> sounds = new();

    void StartAudio()
    {
        music = gameObject.AddComponent<AudioSource>();
        effects = gameObject.AddComponent<AudioSource>();
        foreach (var key in new[] {"Salto", "Cristal", "Dano", "Portal", "Vitoria"})
            sounds[key] = Resources.Load<AudioClip>("Sons/" + key);
        music.clip = Resources.Load<AudioClip>("Sons/Horizonte");
        music.loop = true;
        music.volume = .32f;
        effects.volume = .76f;
        music.mute = effects.mute = muted;
        music.Play();
        if (entering) Sound("Portal");
        if (retry) Sound("Dano");
        entering = retry = false;
    }

    public void Sound(string key)
    {
        if (sounds.TryGetValue(key, out var clip) && clip) effects.PlayOneShot(clip);
    }

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1;
        level = SceneManager.GetActiveScene().buildIndex + 1;
        if (level == 1) ResetRun();
        if (scoreText) scoreText.enabled = false;
        total = FindObjectsByType<Collectible>().Length;
        world.Draw(level);
        StartAudio();
    }

    void Update()
    {
        if (loading) return;
        flash -= Time.unscaledDeltaTime;
        if (Input.GetKeyDown(KeyCode.M))
        {
            muted = !muted;
            music.mute = effects.mute = muted;
        }
        if (!won && Input.GetKeyDown(KeyCode.Escape))
        {
            paused = !paused;
            if (paused) { music.Pause(); effects.Pause(); }
            else { music.UnPause(); effects.UnPause(); }
            Time.timeScale = paused ? 0 : 1;
        }
        if (Input.GetKeyDown(KeyCode.R)) Load(won ? "Level01" : SceneManager.GetActiveScene().name);
    }

    void Load(string scene)
    {
        loading = true;
        Time.timeScale = 1;
        SceneManager.LoadScene(scene);
    }

    public void Finish(string next)
    {
        if (Stopped) return;
        if (level == 3) { won = true; music.Stop(); Sound("Vitoria"); Time.timeScale = 0; return; }
        if (string.IsNullOrWhiteSpace(next)) return;
        entering = true;
        bank += score;
        previous += crystals;
        Load(next);
    }

    public void CollectCrystal(int points)
    {
        if (Stopped) return;
        Sound("Cristal");
        score += points;
        crystals++;
        flash = .35f;
    }

    public void LoseLife()
    {
        if (Stopped) return;
        if (--lives == 0) { retry = true; Load(SceneManager.GetActiveScene().name); }
        else Sound("Dano");
    }

    void OnGUI()
    {
        float w = Screen.width, h = Screen.height;
        float u = Mathf.Min(w / 960f, h / 540f);
        var style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
        void Panel(Rect area)
        {
            GUI.color = new Color(.035f,.055f,.14f,.92f);
            GUI.DrawTexture(area, Texture2D.whiteTexture);
            GUI.color = Color.white;
        }
        void Label(float y, int size, string msg, Color color)
        {
            style.fontSize = Mathf.RoundToInt(size*u);
            style.normal.textColor = color;
            GUI.Label(new Rect(0,y-20*u,w,40*u),msg,style);
        }
        Panel(new Rect(0,0,w,40*u));
        Label(20*u,18,$"FASE   {level} / 3          CRISTAIS   {crystals} / {total}          PONTOS   {bank+score}          VIDAS   {lives}       M   {(muted ? "SEM SOM" : "SOM")}",flash>0 ? Color.yellow : Color.cyan);
        if (won || paused)
        {
            Panel(new Rect(0,h/2-85*u,w,170*u));
            Label(h/2-45*u,30,won ? "Você venceu!" : "Pausa",Color.cyan);
            Label(h/2,18,won ? $"{bank+score} pontos   •   {previous+crystals} cristais" : "Setas ou WASD para mover e subir   •   Espaço para pular   •   Shift para correr",Color.white);
            Label(h/2+45*u,16,won ? "R   Jogar novamente" : "Esc   Continuar         R   Reiniciar fase",Color.yellow);
        }
    }
}

class PixelWorld
{
    // Texturas em baixa resolução preservam as dimensões dos colisores.
    readonly System.Collections.Generic.List<Object> resources = new System.Collections.Generic.List<Object>();
    public void Clear() { foreach (var obj in resources) Object.Destroy(obj); resources.Clear(); }

    static Color32 Paint(string value)
    {
        ColorUtility.TryParseHtmlString("#"+value,out var color);
        return color;
    }

    void Stamp(SpriteRenderer sr,int w,int h,System.Func<int,int,Color32> pixel)
    {
        var tex = new Texture2D(w,h,TextureFormat.RGBA32,false);
        tex.filterMode = FilterMode.Point;
        var data = new Color32[w*h];
        for(int y=0;y<h;y++)
            for(int x=0;x<w;x++) data[x+y*w] = pixel(x,y);
        tex.SetPixels32(data);
        tex.Apply(false,true);
        sr.sprite = Sprite.Create(tex,new Rect(0,0,w,h),Vector2.one*.5f,w,0,SpriteMeshType.FullRect);
        resources.Add(sr.sprite);
        resources.Add(tex);
        sr.color = Color.white;
        sr.transform.localScale = Vector3.Scale(sr.transform.localScale,new Vector3(1,(float)w/h,1));
    }

    public void Draw(int level)
    {
        var ink = Paint("141634");
        var light = Paint("e4fffa");
        var mint = Paint(level==1 ? "67f5bf" : level==2 ? "ffcd77" : "da9bff");
        var sky = new GameObject("Horizonte").AddComponent<SpriteRenderer>();
        sky.sortingOrder = -100;
        sky.transform.localScale = new Vector3(24,10,1);
        Stamp(sky,432,180,(x,y)=>{
            float ridge = 74+20*Mathf.Sin(x*.045f)+8*Mathf.Sin(x*.12f);
            if(y<34+12*Mathf.Cos(x*.08f)) return ink;
            if(y<ridge) return Paint("303263");
            if(y<ridge+3) return Paint("575392");
            if((x-294)*(x-294)+(y-131)*(y-131)<245) return light;
            if((x*719+y*37+x*y)%601==0) return light;
            return Color.Lerp(level==1 ? Paint("49b6bb") : level==2 ? Paint("ed886c") : Paint("b87bcc"),ink,Mathf.Floor(y/6f)/30);
        });
        Camera.main.orthographicSize = Mathf.Max(5,9f/Camera.main.aspect);
        foreach(var sr in Object.FindObjectsByType<SpriteRenderer>())
        {
            string n=sr.name;
            if(n.StartsWith("Crystal"))
            {
                sr.sortingOrder=3;
                Stamp(sr,12,12,(x,y)=>{
                    float d=Mathf.Abs(x-5.5f)+.8f*Mathf.Abs(y-5.5f);
                    return d>5 ? default(Color32) : d>4 ? light : x<5 ? Paint("80ffff") : y>x-4 ? Paint("18caff") : Paint("516aff");
                });
            }
            else if(n.StartsWith("Platform") || n=="Ground")
            {
                int w=Mathf.RoundToInt(sr.transform.localScale.x*16);
                int h=n=="Ground"?16:6;
                // O sprite quadrado mantém a escala dos colisores.
                Stamp(sr,w,w,(x,row)=>{
                    int y=row*h/w;
                    if(y==h-1)return mint;
                    if(y==h-2)return Paint("268a91");
                    if(y==0 || (x+5*(y/4))%13==0 || y%4==0)return ink;
                    return (x+y*31)%17==0 ? Paint("666498") : Paint("403a6a");
                });
            }
            else if(n=="Ladder")
            {
                sr.sortingOrder=-2;
                Stamp(sr,64,64,(x,y)=>x<9 || x>54 || y%9<2 ? Paint("efb967") : default(Color32));
            }
            else if(n.StartsWith("Hazard"))
                Stamp(sr,24,24,(x,y)=>y>23-6*Mathf.Abs(x%8-4) ? default(Color32) : y>13 ? light : Paint("ff496b"));
            else if(n.StartsWith("Enemy"))
                Stamp(sr,16,16,(x,y)=>{
                    if(y>12 && x!=3 && x!=12 || y<2 && x>4 && x<11)return default(Color32);
                    if(y>=6 && y<10 && x>1 && x<14)return (x==5 || x==10) ? light : ink;
                    return y<4 ? Paint("922e68") : Paint("fc5275");
                });
            else if(n=="Portal")
            {
                sr.sortingOrder=-1;
                Stamp(sr,24,24,(x,y)=>{
                    float d=Mathf.Abs(x-11.5f)+Mathf.Max(0,y-17);
                    return d>11 ? default(Color32) : d>9 || y<2 ? mint : d>7 ? Paint("7754db") : ink;
                });
            }
            else if(n=="Player") sr.sortingOrder=5;
        }
    }
}



