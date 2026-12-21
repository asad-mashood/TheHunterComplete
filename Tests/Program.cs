using System;
using System.Collections.Generic;
using System.Linq;
using Canopy;
using static Canopy.Hunt;
using V = System.Numerics.Vector3;

// Run from Tests with dotnet run. These deterministic domain tests do not require a Unity license.
internal sealed class Test
{
    const float Dt = .025f;
    readonly Hunt g = new Hunt();
    int assertions, failures;
    readonly List<string> sounds = new List<string>();
    int saves;

    void Check(bool pass, string action)
    {
        assertions++;
        if (pass) return;
        failures++;
        Console.WriteLine($"FAIL   {g.Mode}   {action}");
    }

    void Step(int frames = 1, float x = 0, float z = 0, bool run = false, bool jump = false, bool attack = false)
    {
        for (int i = 0; i < frames; i++) g.Tick(Dt, x, z, run, jump && i == 0, attack && i == 0);
    }

    // Isolate a single subject for rules that should not depend on procedural spawn positions.
    Actor Subject(int mode, int type, float distance)
    {
        g.Start(mode);
        g.actors.Clear();
        g.yaw = 0;
        var a = new Actor(type, g.hero.p + P(0, distance));
        g.actors.Add(a);
        sounds.Clear();
        return a;
    }

    void Spawns(int mode)
    {
        g.Start(mode);
        Check(g.Guards == 3 + mode && g.actors.Count(a => a.type == 3) == g.Guards, "guard count");
        Check(g.Goal == 3 + mode * 2 && g.actors.Count(a => a.type == 1 || a.type == 2) == g.Goal, "animal count");
        Check(g.Range == new[] { 3, 5, 8 }[mode] && g.Damage == new[] { 5, 10, 20 }[mode], "danger settings");
        Check(g.hero.hp == 100 && g.hero.p == g.entry && g.page == Page.Play, "player reset");
        Check(g.bow && g.arrows == 12 && g.stamina == 100, "starting equipment");
        Check(g.actors.All(a => Bound(a.p) == a.p && !g.props.Any(o => (o.p-a.p).Length() < o.radius+.35f)), "safe placement");
        g.page = Page.Pause;
        var old = g.hero.p;
        Step(10, z:1, jump:true, attack:true);
        Check(g.hero.p == old && g.time == 0 && g.arrows == 12, "pause freezes simulation");
    }

    void Movement(int mode)
    {
        g.Start(mode);
        g.yaw = 0;
        var p = g.hero.p;
        Step(4, z:1);
        float walk = V.Distance(p, g.hero.p);
        Check(walk > 0 && g.hero.p.Z > p.Z, "forward");
        p = g.hero.p;
        Step(4, x:1, z:1, run:true);
        float sprint = V.Distance(p, g.hero.p);
        Check(sprint > walk && sprint < 2.1f * walk && g.stamina < 100, "sprint and stamina");
        float energy = g.stamina;
        Step(85);
        Check(g.stamina > energy && g.stamina <= 100, "stamina recovery");
        g.crouch = true;
        p = g.hero.p;
        Step(4, z:1);
        Check(V.Distance(p, g.hero.p) < walk, "crouched speed");
        g.crouch = false;
        Step(14, jump:true);
        Check(g.lift > 1, "jump");
        Step(32);
        Check(g.lift == 0, "landing");
        Check(g.Move(P(-22,-16), P(0,1), 0).Z < -15.4f && g.Move(P(-22,-16), P(0,1), 1.2f).Z == -15, "jumpable obstacle");
        var a = Subject(mode, 1, 3);
        Step(3);
        Check(a.alert && (a.p-g.hero.p).Length() > 3, "animal flight");
    }

    void Guards(int mode)
    {
        var b = Subject(mode, 3, 1.2f);
        Step(1);
        Check(b.wind > 0 && g.hero.hp == 100, "warning before contact");
        b.p = g.hero.p + P(0, g.Range + 2);
        Step(43);
        Check(g.hero.hp == 100, "outside warning radius");
        b = Subject(mode, 3, 1.2f);
        Step(47);
        Check(g.hero.hp == 100 - g.Damage, "single hit");
        Step(22);
        Check(g.hero.hp == 100 - g.Damage, "cooldown");
        for (int i=0; i<3600 && g.page==Page.Play; i++) Step();
        Check(g.hero.hp == 0 && g.page == Page.Fallen, "fall");
        Step(72);
        Check(g.page == Page.Fallen, "defeat delay");
        Step(12);
        Check(g.page == Page.Lost, "game over");
        b = Subject(mode, 3, -1.6f);
        g.bow = false;
        Check(g.Target() == null, "rear subject");
        b.p = g.hero.p + P(0, 1.4f);
        Step(1, attack:true);
        Step(1, attack:true);
        Check(b.hp == 1, "melee cooldown");
        Step(23);
        Step(1, attack:true);
        Check(b.hp == 0 && g.score == 0 && g.earned == 0, "guard excluded from hunt");
    }

    void Fieldcraft(int mode)
    {
        var a = Subject(mode, 1, 18);
        a.timer = 3; a.dir = V.Zero;
        g.aiming = true;
        Step(70);
        Check(g.steady > .95f && g.Target()==a, "steady aim");
        g.bow = false;
        Check(g.Target()==null, "melee range");
        g.bow = true;
        g.hero.hp = 97;
        int wallet = g.coins, before = saves;
        Step(1, attack:true);
        Check(g.arrows == 11 && g.score == 1 && a.hp <= 0, "ranged hunt");
        Check(g.clean == 1 && g.Quality == "Pristine" && g.earned == g.deerCoins+50, "precision score");
        Check(g.hero.hp == 100 && g.earned >= g.deerCoins && g.coins == wallet + g.earned, "reward and capped heal");
        Check(saves > before && g.points > 0, "progress recorded");
        Check(!g.canCollect, "distant trophy");
        g.hero.p = a.p;
        Step(1);
        int bank = g.coins;
        Check(g.canCollect, "near trophy");
        g.Collect();
        Check(g.coins == bank + 25 && g.trophies == 1 && g.arrows==12, "collection credit");
        bank = g.coins;
        g.Collect();
        Check(g.coins == bank && g.trophies == 1, "no duplicate trophy");
        g.Start(mode);
        Check(g.earned == 0 && g.score == 0 && g.trophies == 0 && g.coins == bank, "wallet survives restart");
        a = Subject(mode, 2, 29);
        g.Call();
        Check(g.callDelay > 0 && a.curious > 0 && sounds.Count(s=>s=="call")==1,"wildlife response");
        g.Call();
        Check(sounds.Count(s=>s=="call")==1,"repeat call cooldown");
        Check(g.Target() == null, "range limit");
        g.arrows = 0;
        a.p = g.hero.p + P(0, 8);
        Step(1, attack:true);
        Check(a.hp > 0 && g.arrows >= 0, "empty inventory");
        a = Subject(mode, 2, 2);
        Step(5);
        Check(g.tracks.Count > 0 && g.suspicion > 0, "tracks and attention");
        a.hp = 0;
        Step(810);
        Check(g.tracks.Count == 0 && g.suspicion == 0, "tracks expire and attention fades");
        a = Subject(mode,1,4);
        var obstacle = new Prop(0,g.hero.p+P(0,2),.6f,6);
        g.props.Add(obstacle);
        Check(g.Target()==null, "tree blocks visibility");
        g.props.Remove(obstacle);
        Check(g.Target()==a, "clear line of sight");
    }

    void Victory(int mode)
    {
        g.Start(mode);
        g.bow = false;
        g.yaw = 0;
        int bank = g.coins;
        var prey = g.actors.Where(a=>a.type != 3).ToList();
        g.actors.RemoveAll(a=>a.type == 3);
        foreach (var a in prey)
        {
            a.p = g.hero.p + P(0,1.3f);
            Step(1, attack:true);
            Step(25);
        }
        Check(g.page == Page.Won && g.score == g.Goal, "victory");
        Check(prey.All(a=>a.dead > 0), "final animal animation");
        Check(g.earned >= prey.Sum(a=>a.type==1 ? g.deerCoins : g.boarCoins) && g.coins == bank + g.earned, "round rewards");
        Check(g.trophies >= 1, "final trophy");
        bank = g.coins;
        g.Select(mode);
        g.Start(mode);
        Check(g.skin == mode && g.hero.hp == 100 && g.score == 0 && g.coins == bank, "retry keeps choice and wallet");
    }

    void Pursuit(int mode)
    {
        // Input-only simulation, no repositioning or edits to health, pickups or actors.
        for(int route=0;route<12;route++){
        g.Start(mode);
        for (int i=0; i<18000 && g.page==Page.Play; i++)
        {
            var target = g.actors.Where(a=>a.hp>0 && a.type!=3)
                .OrderBy(a=>(a.p-g.hero.p).Length()+((route/2)==1?a.p.X*.35f:(route/2)==2?-a.p.Z*.43f:0)).First();
            V dir = target.p - g.hero.p;
            g.yaw = Bearing(dir);
            var f = Forward(g.yaw);
            bool avoid = g.props.Any(o=>o.height>2 && (o.p-g.hero.p-f*1.5f).Length()<o.radius+.7f);
            g.bow=g.arrows>0;
            bool clear=g.Target()==target||(route>=6 && g.Target()!=null);
            if(route>=6 && g.Target()!=null && g.Target().type==3 && (g.Target().p-g.hero.p).Length()<2.8f)g.bow=false;
            g.aiming=clear&&route%2==1;g.crouch=g.aiming;
            var danger=g.actors.Any(a=>a.hp>0 && a.wind>.25f && a.wind<.51f && g.grace<.3f);
            bool stuck=!clear&&i%155>128;
            Step(1, clear ? 0 : avoid||stuck ? (route%2==0?1:-1) : 0, clear ? 0 : 1, !clear && g.stamina>68, danger, clear&&g.ready);
        }
        Console.WriteLine($"  route {route+1} {g.page} ({g.score}/{g.Goal})");
        if(g.page==Page.Won)break;
        }
        Check(g.page==Page.Won,"automated pursuit");
        Console.WriteLine($"{g.MapName,-14} {g.Mode,-8} {g.page,-8} {g.score}/{g.Goal} animals     {g.hero.hp} HP     {g.time:0.0} simulated seconds");
    }

    sealed class Surface : Interface
    {
        public override void Box(float x,float y,float w,float h,int color,float alpha=1){}
        public override void Text(string s,float x,float y,int size,int color){}
        public void Tap(int x,int y){ mx=x; my=y; click=true; UI(); click=false; }
    }

    void Navigation()
    {
        var ui = new Surface();
        var game = ui.g;
        void Tap(int x,int y,Page expected)
        {
            var from=game.page;
            ui.Tap(x,y);
            Check(game.page==expected,$"UI {from} to {expected}");
        }
        Tap(200,503,Page.Controls);
        Tap(200,598,Page.Menu);
        Tap(410,314,Page.Journal);
        ui.Escape();
        Tap(410,565,Page.Credits);
        ui.Escape();
        Tap(410,503,Page.Settings);
        var guide=game.guide;
        Tap(200,459,Page.Settings);
        Check(game.guide!=guide,"map hint toggle");
        ui.Escape();
        game.coins=300;
        Tap(410,314,Page.Journal);Tap(442,247,Page.Journal);
        Pay(200,385,Page.Journal);Check(game.tracker&&game.coins==0,"track purchase");
        ui.Escape();
        game.coins=60;
        Tap(200,620,Page.Shop);
        Pay(200,245,Page.Shop);Check(game.spares==5&&game.coins==0,"arrow purchase");
        game.coins=1050;
        void Pay(int x,int y,Page next){
            var before=game.coins;var page=game.page;
            Tap(x,y,page);Check(!ui.Confirming&&game.coins==before,"preview free");
            for(int repeat=0;repeat<4;repeat++)Tap(x,y,page);
            Check(!ui.Confirming&&game.coins==before,"repeated previews never buy");
            Tap(799,635,page);Check(ui.Confirming&&game.coins==before,"only Buy asks");
            Tap(455,462,page);Check(!ui.Confirming&&game.coins==before,"no cancels");
            Tap(x,y,page);Tap(799,635,page);Tap(734,462,next);
        }
        Pay(138,355,Page.Shop);Check(game.Gear=="Sunflare"&&game.coins==700,"sun artwork purchase");
        Pay(400,355,Page.Shop);Check(game.Gear=="Frostwing"&&game.coins==0,"ice artwork purchase");
        game.skin=1;Check(game.HeroName=="Sheru Bhai","hunter name");game.skin=0;
        ui.Escape();Check(game.page==Page.Menu,"inventory return");
        Tap(200,314,Page.Heroes);
        Tap(200,448,Page.Heroes);
        Check(game.skin==0,"locked hero");
        Tap(200,448,Page.Heroes);Tap(799,635,Page.Heroes);Tap(734,462,Page.Heroes);
        Check(ui.Confirming&&game.skin==0&&game.coins==0,"insufficient funds");
        ui.Escape();Check(!ui.Confirming&&game.skin==0,"escape cancels");
        game.coins=1400;
        Pay(200,448,Page.Heroes);
        Check(game.skin==0&&game.Has(false,2),"unlock separate from play");
        Tap(200,448,Page.Heroes);Tap(200,448,Page.Heroes);
        Check(game.skin==0&&!ui.Confirming,"owned character preview");
        Tap(799,635,Page.Heroes);Check(game.skin==2,"explicit play");
        Tap(214,258,Page.Heroes);
        for(int j=0;j<5;j++)Tap(453,311,Page.Heroes);
        Check(ui.PreviewSkin==3&&ui.GuardView&&!ui.Confirming&&game.partner==-1,"locked guard preview");
        game.wins=1;game.coins+=750;
        Pay(453,311,Page.Heroes);
        Check(game.partner==-1&&game.skin==2,"buy without assigning");
        Tap(453,311,Page.Heroes);Tap(453,311,Page.Heroes);
        Check(game.partner==-1&&!ui.Confirming,"owned guard preview");
        Tap(799,635,Page.Heroes);Check(game.partner==3,"explicit assign");
        Tap(200,620,Page.Menu);
        Tap(410,430,Page.Maps);
        Pay(200,368,Page.Modes);
        Tap(200,471,Page.Play);
        Check(game.map==1 && game.mode==2,"map and difficulty selection");
        game.showMap=true;
        ui.Escape();
        Check(!game.showMap && ui.Playing,"close expanded map first");
        ui.Escape();
        Tap(410,490,Page.Settings);
        ui.Escape();
        Check(game.page==Page.Pause,"settings return to pause");
        Tap(200,550,Page.Maps);
        Tap(200,265,Page.Confirm);
        Tap(410,430,Page.Maps);
        Check(game.map==1,"cancel map change");
        Pay(200,471,Page.Confirm);
        Tap(200,430,Page.Play);
        Check(game.coins==0 && game.map==2 && game.mode==2,"confirm map change");
        ui.Escape();
        Tap(200,435,Page.Play);
        ui.Escape();
        Tap(200,490,Page.Menu);
        Tap(200,565,Page.Confirm);
        Tap(410,430,Page.Menu);
        Check(!ui.quit,"quit cancelled");
        Tap(200,565,Page.Confirm);
        ui.Tap(200,430);
        Check(ui.quit,"quit confirmed");
    }

    void Saga(){
        var trade=new Surface();trade.g.chapter=7;trade.g.coins=450;trade.g.ContinueStory();trade.g.hero.p=trade.g.mission;
        trade.Use();Check(!trade.Confirming&&!trade.g.boots,"preview boots");trade.Use();Check(!trade.Confirming,"repeat E preview");for(int rep=0;rep<5;rep++)trade.Tap(704,609);Check(!trade.Confirming,"boot preview area stays safe");trade.Tap(384,609);Check(trade.Confirming,"separate boot buy");trade.Escape();
        Check(trade.g.coins==450&&!trade.g.boots,"cancel boots");
        trade.Use();trade.Use();trade.Tap(384,609);trade.Tap(734,462);Check(trade.g.coins==250&&trade.g.boots,"confirm boots once");
        var endings=new System.Collections.Generic.HashSet<string>();
        for(int state=0;state<4;state++){
            var route=new Hunt();route.coins=0;
            for(int choice=0;choice<2;choice++){
                route.chapter=choice==0?10:13;route.meat=route.Cargo;route.ContinueStory();
                route.hero.p=route.mission;
                Check(route.Choice,"choice available");
                if((state&(1<<choice))!=0)route.Share();else route.Interact();
                Check(route.meat==0,"supplies delivered");
            }
            Check(route.aid==state&&route.coins==((state&1)==0?500:0)+((state&2)==0?700:0),"choice and payout");
            route.hero.p=route.mission;route.Interact();
            Check(route.page==Page.Finale&&endings.Add(route.Ending),"unique ending");
            route.ContinueStory();Check(route.aid==0&&route.chapter==0,"new campaign resets decisions");
        }
        var h=new Hunt();h.props.Clear();h.skin=1;
        int cheers=0;h.sound=n=>{if(n=="sheru")cheers++;};
        void Take(){
            for(int i=0;i<h.actors.Count;i++)h.actors[i].p=P(14+i,15);
            var next=h.actors.First(a=>a.hp>0&&a.type!=3);
            h.hero.p=P(0,0);h.yaw=0;h.hero.cool=0;h.stamina=100;h.bow=false;
            next.p=P(0,1.2f);h.Tick(Dt,0,0,false,false,true);
        }
        h.ContinueStory();
        Check(h.Cabin&&h.chapter==0,"home opening");
        h.Interact();Check(h.chapter==0,"interaction requires proximity");
        for(int n=0;n<15;n++){
            Check(h.chapter==n&&h.page==Page.Play,"story stage "+n);
            if(h.Cabin||h.TaskOnly){
                var amount=h.coins;
                if(h.Cargo>0)Check(h.meat==h.Cargo,"delivery cargo "+n);
                h.hero.p=h.mission;
                if(!h.Cabin&&n!=11)Check(h.Talking&&h.Speaker.Length>0,"conversation "+n);
                h.Interact();
                if(n==3)Check(h.Has(false,12),"guide joined");
                if(n==5||n==10||n==13)Check(h.meat==0,"consumed cargo "+n);
                if(n==6)Check(h.coins==amount+450&&h.Available==h.coins-200,"protected earnings");
                if(n==7)Check(h.coins==amount-200&&h.boots,"trail boots");
            }else{
                for(int j=0;j<h.Quota;j++)Take();
                Check(h.page==Page.Won,"chapter victory");
                h.Retry();
            }
        }
        Check(h.page==Page.Finale&&h.finished&&h.chapter==15,"story ending");
        Check(cheers==4,"three Sheru victories plus finale");
        int wallet=h.coins;h.chapter=14;h.ContinueStory();h.hero.p=h.mission;h.Interact();
        Check(h.coins==wallet,"one completion bonus");
        foreach(int mode in new[]{3,4}){
            h.Start(mode);
            for(int i=0;i<h.Quota;i++)Take();
            Check(h.page==Page.Won&&h.score==3+2*mode,"extended quota "+mode);
        }
        h.Start(5);
        for(int i=0;i<100;i++){
            int damage=h.Damage;float heat=h.Heat;Take();
            Check(h.page==Page.Play&&h.score==i+1&&h.Damage>damage&&h.Heat>heat&&h.actors.Count==11&&h.actors.All(a=>a.hp>0),"endless escalation "+i);
        }
        h.Retry();Check(h.Endless&&h.score==0&&h.endlessBest==100,"endless record");
        h.Home();Check(!h.story&&h.page==Page.Menu,"back to menu");
    }
    // Second story: One Night Out, from the last class to the drive home.
    void Night()
    {
        var t = new Hunt();
        t.props.Clear();
        var campus = new Campus(t);
        Check(t.blocks.Count > 60 && campus.pts.Count > 30000 && campus.pts.Count % 3 == 0, "campus built");
        Check(campus.colors.Any(c => (c & Shape.Glow) != 0) && campus.pts.All(v => float.IsFinite(v.LengthSquared())), "campus lights and finite mesh");
        Check(campus.pts.All(v => v.X > 200), "campus far from the valley");
        void Take()
        {
            for (int i = 0; i < t.actors.Count; i++) t.actors[i].p = P(14 + i, -20);
            var next = t.actors.First(a => a.hp > 0 && a.type != 3);
            t.hero.p = P(0, 0); t.yaw = 0; t.hero.cool = 0; t.stamina = 100; t.bow = false;
            next.p = P(0, 1.2f); t.Tick(Dt, 0, 0, false, false, true);
        }
        int wallet = t.coins;
        t.ContinueTrip();
        Check(t.trip && !t.story && t.leg == 0 && t.Indoor && t.OnCampus && t.TaskOnly && t.Goal == 0 && t.Guards == 0, "classroom opening");
        for (int i = 0; i < 240; i++) t.Tick(Dt, 0, 1, true, false, false);
        Check(t.hero.p.Z <= 424.21f && t.Indoor, "classroom wall stops you");
        t.hero.p = Uni(0, 417.2f);
        for (int i = 0; i < 240; i++) t.Tick(Dt, -1, 0, true, false, false);
        Check(t.hero.p.X >= CX - 6.21f, "side wall stops you");
        t.hero.p = Uni(0, 417.2f);
        t.Interact();
        Check(t.leg == 0, "talking needs you close");
        for (int n = 0; n < Legs; n++)
        {
            Check(t.leg == n && t.page == Page.Play, "night stage " + n);
            if (t.Driving)
            {
                Check(t.DriveLine.Contains(":"), "car chatter " + n);
                for (int i = 0; i < (int)(RideTime / Dt) + 4 && t.leg == n; i++) t.Tick(Dt, 0, 0, false, false, false);
                Check(t.leg == n + 1 && !t.Driving, "drive " + n);
                continue;
            }
            if (t.TripHunt)
            {
                Check(t.Goal == t.Quota && t.Guards == (n == 4 ? 2 : 0), "hunt setup " + n);
                if (n == 8) Check(t.actors.Where(a => a.type != 3).All(a => a.type == 2), "boars at night");
                Check(t.actors.Where(a => a.type != 3).All(a => (a.p - CampFire).Length() > 9), "animals start away from camp");
                int quota = t.Quota;
                for (int j = 0; j < quota; j++) Take();
                Check(t.page == Page.Play && t.leg == n + 1 && t.advance > 0, "night hunt " + n);
                for (int i = 0; i < 200 && t.advance > 0; i++) t.Tick(Dt, 0, 0, false, false, false);

                continue;
            }
            if (t.Cargo > 0) Check(t.meat >= t.Cargo, "meat for the barbecue");
            t.hero.p = t.mission;
            Check(t.Talking && t.Speaker.Length > 0 && t.Line.Contains(":"), "conversation " + n);
            int meat = t.meat;
            if (n == 0) for (int i = 0; i < 200 && t.leg == 0; i++) t.Tick(Dt, 0, 0, false, false, false); else t.Interact();
            if (n == 7) Check(t.meat == meat - 3 && t.Feasting && t.leg == 7, "barbecue uses the meat");
            if (n == 9) Check(t.Sleeping && t.leg == 9, "night in the tent");
            for (int i = 0; i < 1000 && t.feast > 0; i++) t.Tick(Dt, 0, 0, false, false, false);
        }
        Check(t.page == Page.Finale && t.tripDone && t.leg == Legs, "night ending");
        Check(t.coins >= wallet + 1500, "first finish reward");
        int after = t.coins; t.ContinueTrip();
        Check(t.leg == 0 && t.page == Page.Play, "replay from the classroom");
        t.leg = 11; t.ContinueTrip(); t.hero.p = t.mission; t.Interact();
        Check(t.coins == after && t.page == Page.Finale, "one finish reward");
        // the river rescue has a clock
        var r = new Hunt();
        r.leg = 6; r.ContinueTrip();
        for (int i = 0; i < (int)(RescueTime / Dt) + 10 && r.page == Page.Play; i++) r.Tick(Dt, 0, 0, false, false, false);
        Check(r.page == Page.Lost, "too late for Hamza");
        r.Retry();
        Check(r.leg == 6 && r.page == Page.Play && r.rescue == RescueTime, "retry the rescue");
        r.Home();
        Check(!r.trip && r.page == Page.Menu, "menu after the night");
        // every scene draws and the camera stays sane
        var ui = new Surface();
        new Campus(ui.g);
        var cast = new Cast(System.IO.File.ReadAllBytes("../Assets/Resources/Stag.bytes"));
        for (int l = 0; l <= Legs; l++)
        {
            ui.g.leg = l; ui.g.ContinueTrip();
            if (l == Legs) { ui.g.leg = Legs; ui.g.page = Page.Finale; }
            for (int frame = 0; frame < 12; frame++)
            {
                ui.g.Tick(Dt, 0, 1, false, false, false);
                ui.Camera(frame * Dt);
                cast.Paint(ui.g, true);
                Check(cast.pts.Count % 3 == 0 && cast.pts.All(v => float.IsFinite(v.LengthSquared())), "scene " + l);
                Check(float.IsFinite((ui.eye - ui.look).Length()) && (ui.eye - ui.look).Length() > .8f, "camera " + l);
            }
            cast.Clear(); cast.Draw(ui.g, ui.g.hero);
            Check(cast.pts.Count > 500 && cast.pts.All(v => v.Y > -.2f && v.Y < 2.6f + ui.g.lift), "student hero " + l);
        }
        Console.WriteLine($"One night out   {Legs} stages   campus {campus.pts.Count / 3} triangles, {t.blocks.Count} solids");
    }
    void Geometry()
    {
        var ui = new Surface();
        var cast = new Cast(System.IO.File.ReadAllBytes("../Assets/Resources/Stag.bytes"));
        bool Valid(Shape s) => s.pts.Count > 1000 && s.pts.Count % 3 == 0 &&
            s.colors.Count == s.pts.Count && s.pts.All(v=>float.IsFinite(v.LengthSquared()));
        for(int i=1;i<=5;i++){
            cast.Clear();cast.Draw(ui.g,new Actor(1,V.Zero){species=i});
            Check(Valid(cast)&&cast.pts.All(v=>v.Length()<3)&&cast.pts.Max(v=>v.Y)>.45f,"wildlife bounds "+i);
        }
        for(int i=3;i<=12;i++){
            cast.Clear();cast.Draw(ui.g,new Actor(0,V.Zero){avatar=i});
            Check(Valid(cast),"crew "+i);
        }
        for (int index=0;index<3;index++)
        {
            ui.g.Select(index);
            ui.g.Start(index);
            ui.g.ChangeMap(index);
            var island = new Island(ui.g);
            Check(Valid(island),"finite terrain geometry");
            for (int frame=0;frame<20;frame++)
            {
                ui.g.Tick(Dt,0,1,false,frame==2,false);
                ui.Camera(frame*Dt);
                cast.Paint(ui.g);
                Check(Valid(cast),"finite animated geometry");
                Check(float.IsFinite((ui.eye-ui.look).Length()) && (ui.eye-ui.look).Length()>1,"valid camera");
            }
            Console.WriteLine($"{ui.g.MapName,-14} {island.pts.Count/3} terrain triangles, {cast.pts.Count/3} dynamic triangles at sample 20");
        }
    }

    public static int Main() => new Test().Run();
    int Run()
    {
        Console.WriteLine("The Hunter | .NET 8 simulation tests | 40 steps per second");
        Console.WriteLine("C# game rules, menu logic, geometry and camera. No Unity rendering, audio playback or physical input devices.");
        g.save = () => saves++;
        g.sound = sounds.Add;
        Check(g.page == Page.Menu, "start menu");
        Check(Axis(true,true,false,false) == 1 && Axis(true,false,false,true) == 0 && Axis(false,false,false,true) == -1, "alternative keys");
        for (int m=0; m<3; m++)
        {
            Spawns(m);
            Movement(m);
            Guards(m);
            Fieldcraft(m);
            Victory(m);
            for(int location=0;location<3;location++)
            {
                g.ChangeMap(location);
                Pursuit(m);
            }
            g.ChangeMap(0);
        }
        g.Start(2);
        for (int map=0; map<3; map++)
        {
            g.ChangeMap(map);
            Check(g.mode == 2 && g.map == map && g.score == 0 && g.hero.hp == 100, "map switch");
        }
        g.Home();
        Check(g.page == Page.Menu, "home");
        g.coins=299;Check(!g.Purchase(),"insufficient funds");
        g.coins=300;Check(g.Purchase()&&g.coins==0&&g.tracker&&!g.Purchase(),"one time upgrade");
        g.Start(0);g.showMap=true;Step(40,z:1);Check(g.time==0,"field map freezes round");
        g.page=Page.Settings;Step(40);Check(g.time==0,"pause settings freeze round");
        Navigation();
        g.coins=349;g.owned=0;g.Buy(1);Check(g.owned==0&&g.coins==349,"blocked purchase");
        g.coins=1110;g.Buy(1);Check(g.gun==1&&g.coins==760,"first unlock");
        g.Buy(1);Check(g.coins==760,"free re-equip");
        g.Buy(2);Check(g.owned==3&&g.coins==60,"second unlock");
        g.spares=0;g.arrows=3;g.Buy(0);Check(g.spares==5&&g.coins==0,"arrow pack");
        g.coins=60;g.arrows=15;g.Buy(0);Check(g.spares==5&&g.coins==60,"capacity");
        g.Start(0);Check(g.gun==2,"loadout persists");
        g.regions=1;g.coins=299;Check(!g.Unlock(true,1)&&g.coins==299,"locked region");
        g.coins=300;Check(g.Unlock(true,1)&&g.Unlock(true,1)&&g.coins==0,"permanent region");
        g.skin=0;g.wins=0;g.people=1;g.coins=750;
        Check(!g.Unlock(false,3)&&g.coins==750,"level gate");
        g.wins=1;Check(g.Unlock(false,3)&&g.coins==0,"unlock rhino");
        g.SetPartner(3);Check(g.partner==3,"assign guard");
        var guard=Subject(0,3,1.4f);guard.wind=.02f;Step(5);
        Check(g.protect>0&&g.hero.hp==100,"guard blocks contact");
        g.Select(3);Check(g.partner==-1,"no duplicate guard");
        for(int i=0;i<6;i++){
            g.coins=0;g.kills=Hunt.Marks[i]-1;g.ClaimBadge(i);Check(g.coins==0,"badge locked");
            g.kills++;g.ClaimBadge(i);g.ClaimBadge(i);Check(g.coins==g.BadgeReward(i),"one reward per badge");
        }
        g.coins=2300;g.Buy(4);Check(g.Gear=="Orchid","orchid");g.Buy(8);Check(g.Gear=="Aurora"&&g.coins==0,"aurora");
        Saga();Night();Geometry();
        Console.WriteLine($"{assertions-failures}/{assertions} checks passed");
        return failures == 0 ? 0 : 1;
    }
}





