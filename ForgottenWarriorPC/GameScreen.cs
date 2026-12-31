// Auto-generated from Forgotten-Warrior_J2ME_EN_v291.jar (GameScreen.class)
#nullable disable
using System;

namespace ForgottenWarriorPC;

public class GameScreen : JCanvas, JRunnable
{
    // Fields
    public JDisplay display;
    public int gg_yy;
    public int tile_size_x;
    public int tile_size_y;
    public int move_gap_x;
    public int move_gap_y;
    public int h_speed;
    public int game_speed;
    public JAudioClip audioClip;
    public int btn_y;
    public int btn_r_x;
    public int START_X;
    public int menu_mode;
    public int sadari;
    public bool ing_ss;
    public DefaultMidlet DF;
    public JRuntime r;
    public JRandom rnd;
    public int tmp_move;
    public JGraphics gg;
    public JRecordStore recordStore;
    public JGraphics buf_g;
    public JImage imgBuf;
    public bool key_pp;
    public bool game_on;
    public bool t_game_on;
    public int screen;
    public int ani_step;
    public int b_step;
    public int m_mode;
    public int p_mode;
    public int vol;
    public int vib;
    public int state;
    public sbyte[] t_byte;
    public int stage;
    public int chap;
    public int h_x;
    public int h_y;
    public int h_idx;
    public int h_dir;
    public int h_mo;
    public int tmp_mo;
    public int mo_stop;
    public int y_gap;
    public int h_dem;
    public int h_hp;
    public int h_max_hp;
    public int mp;
    public int max_mp;
    public int h_att;
    public int att_d;
    public int w_x;
    public int w_x1;
    public int w_x2;
    public int w_y;
    public int w_y1;
    public int w_y2;
    public int w_dir;
    public int w_rng;
    public int w_dem;
    public int w_att;
    public int gold;
    public int special;
    public int god;
    public int auto_move;
    public string msg;
    public int[] sn_m;
    public string[] strSN;
    public int[] item_p;
    public int[] pt;
    public int[] e_stage;
    public int[] e_x;
    public int[] e_y;
    public int[] e_y_gap;
    public int[] e_k;
    public int[] e_hp;
    public int[] e_max_hp;
    public int[] e_att;
    public int[] e_att_time;
    public int[] e_ai;
    public int[] e_dir;
    public int[] e_ai_time;
    public int[] e_mo;
    public int[] e_idx;
    public int[] e_rng;
    public int[] e_et;
    public int[] e_tt;
    public int[] e_mo_stop;
    public int[] e_w_x;
    public int[] e_w_y;
    public int[] e_w_dir;
    public int[] ai_class;
    public int[] o_x;
    public int[] o_y;
    public int[] o_k;
    public int[] o_st;
    public sbyte[][] map;
    public JImage imgLL;
    public JImage imgSlot;
    public JImage imgOk;
    public JImage[] imgNum;
    public JImage imgDD;
    public JImage imgPT;
    public JImage imgM_back;
    public JImage imgM_back2;
    public JImage imgCh;
    public JImage imgTTT;
    public JImage imgTTT2;
    public JImage[] imgTile;
    public JImage[] imgOB;
    public JImage[] imgDe;
    public JImage[] imgDDD;
    public JImage imgPilll;
    public JImage imgAw;
    public JImage imgWel;
    public JImage[] imgHero;
    public JImage imgFF;
    public JImage imgPil;
    public JImage imgRing;
    public JImage[] imgEnemy;
    public JImage imgE_box;
    public JImage[] imgE;
    public JImage imgBim;
    public JImage[] imgE_att;
    public JImage[] imgDead;
    public JImage imgEff;
    public JImage imgLogo;
    public JImage imgIkey;
    public JImage imgGetItem;
    public JImage imgConCon;
    public JImage imgM_menu;
    public JImage imgOn;
    public JImage imgOff;
    public JImage imgCheck;
    public JImage imgSkip;
    public JImage imgPlay;
    public JImage imgOp;
    public JImage imgPause;

    public GameScreen() {}

    public void _init(DefaultMidlet p0, JDisplay p1)
    {
        JVal[] S = new JVal[6];
        JVal[] V = new JVal[5];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.O(p0);
        V[2] = JVal.O(p1);
        int _nextPc = 0;
        int _tryPc = 0;
        while (true) {
        try {
        switch (_nextPc) {
            case 0: goto L0;
            case 720: goto L720;
        }
        L0:;
        S[sp++] = V[0];
        _tryPc = 1;
        sp--;
        S[sp++] = V[0];
        S[sp++] = JVal.I(11);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.gg_yy = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(30);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.tile_size_x = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(32);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.tile_size_y = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(10);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.move_gap_x = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(8);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.move_gap_y = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(235);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.btn_r_x = _v; }
        S[sp++] = V[0];
        S[sp++] = V[2];
        { var _v = ((JDisplay)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.display = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(3);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_speed = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(55);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.game_speed = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JAudioClip)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.audioClip = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(298);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.btn_y = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.START_X = _v; }
        S[sp++] = V[0];
        _tryPc = 75;
        {  S[sp++] = JVal.O(JRuntime.getRuntime()); }
        { var _v = ((JRuntime)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.r = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(new JRandom());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 86;
        { var _recv = (JRandom)S[--sp].o; _recv._init(); }
        { var _v = ((JRandom)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.rnd = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.tmp_move = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JRecordStore)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.recordStore = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.key_pp = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.game_on = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.t_game_on = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.vol = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2000);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.stage = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.chap = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(100);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.max_mp = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_rng = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(4);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        { var _v = ((int[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.sn_m = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(5);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        { var _v = ((int[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.item_p = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        { var _v = ((int[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.pt = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        { var _v = ((int[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.e_stage = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        { var _v = ((int[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.e_x = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        { var _v = ((int[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.e_y = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        { var _v = ((int[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.e_y_gap = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        { var _v = ((int[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.e_k = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        { var _v = ((int[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.e_hp = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        { var _v = ((int[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.e_max_hp = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        { var _v = ((int[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.e_att = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        { var _v = ((int[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.e_att_time = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        { var _v = ((int[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.e_ai = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        { var _v = ((int[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.e_dir = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        { var _v = ((int[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.e_ai_time = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        { var _v = ((int[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.e_mo = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        { var _v = ((int[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.e_idx = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        { var _v = ((int[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.e_rng = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        { var _v = ((int[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.e_et = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        { var _v = ((int[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.e_tt = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        { var _v = ((int[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.e_mo_stop = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        { var _v = ((int[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.e_w_x = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        { var _v = ((int[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.e_w_y = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        { var _v = ((int[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.e_w_dir = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        { var _v = ((int[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.ai_class = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(10);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new JImage[_n]); }
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgNum = _v; }
        S[sp++] = V[0];
        S[sp++] = V[1];
        { var _v = ((DefaultMidlet)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.DF = _v; }
        S[sp++] = JVal.O(new JThread());
        S[sp] = S[sp - 1]; sp++;
        S[sp++] = V[0];
        _tryPc = 366;
        { var _a0 = ((JRunnable)(S[--sp]).o); var _recv = (JThread)S[--sp].o; _recv._init(_a0); }
        _tryPc = 369;
        { var _recv = (JThread)S[--sp].o; _recv.start(); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        _tryPc = 374;
        { var _a0 = ((S[--sp]).i != 0); var _recv = (GameScreen)S[--sp].o; _recv.setFullScreenMode(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.item_p); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(120);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.item_p); }
        S[sp++] = JVal.I(1);
        S[sp++] = JVal.I(200);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.item_p); }
        S[sp++] = JVal.I(2);
        S[sp++] = JVal.I(340);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.item_p); }
        S[sp++] = JVal.I(3);
        S[sp++] = JVal.I(35);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.item_p); }
        S[sp++] = JVal.I(4);
        S[sp++] = JVal.I(55);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("d");
        S[sp++] = JVal.I(3);
        _tryPc = 423;
        { var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.printStage(_a0, _a1); }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/ps.png");
        _tryPc = 429;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgPT = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new JImage[_n]); }
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgE = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/concon.png");
        _tryPc = 446;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgConCon = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/m_skip.png");
        _tryPc = 455;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgSkip = _v; }
        S[sp++] = JVal.I(0);
        V[3] = S[--sp];
        goto L540;
        L466:;
        S[sp++] = V[3];
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L504; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgE); }
        S[sp++] = V[3];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 480;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/logo");
        _tryPc = 485;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[3];
        _tryPc = 489;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 494;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 497;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 500;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        L504:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgNum); }
        S[sp++] = V[3];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 513;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/");
        _tryPc = 518;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[3];
        _tryPc = 522;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 527;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 530;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 533;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        V[3].i += 1;
        L540:;
        S[sp++] = V[3];
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L466; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/ikey.png");
        _tryPc = 549;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgIkey = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/getitem.png");
        _tryPc = 558;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgGetItem = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/pil1.png");
        _tryPc = 567;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgPilll = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/fff0.png");
        _tryPc = 576;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgRing = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/aw.png");
        _tryPc = 585;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgAw = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/wel.png");
        _tryPc = 594;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgWel = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/on.png");
        _tryPc = 603;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgOn = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/off.png");
        _tryPc = 612;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgOff = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/ch.png");
        _tryPc = 621;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgCh = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/m_back.png");
        _tryPc = 630;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgM_back = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/m_back2.png");
        _tryPc = 639;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgM_back2 = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/b_option.png");
        _tryPc = 648;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgOp = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/b_play.png");
        _tryPc = 657;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgPlay = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/b_pause.png");
        _tryPc = 666;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgPause = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/ok.png");
        _tryPc = 675;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgOk = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/arrow.png");
        _tryPc = 684;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgCheck = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/ttt.png");
        _tryPc = 693;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgTTT = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/ttt2.png");
        _tryPc = 702;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgTTT2 = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/logo.png");
        _tryPc = 711;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgLogo = _v; }
        goto L724;
        L720:;
        V[3] = S[--sp];
        goto L724;
        L724:;
        return;
        } catch (System.Exception _ex) {
            if (_tryPc >= 426 && _tryPc < 717) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 720; continue; }
            throw;
        }
        }
    }

    public void addStage(string p0, int p1)
    {
        JVal[] S = new JVal[7];
        JVal[] V = new JVal[11];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.O(p0);
        V[2] = JVal.I((int)(p1));
        int _nextPc = 0;
        int _tryPc = 0;
        while (true) {
        try {
        switch (_nextPc) {
            case 0: goto L0;
            case 237: goto L237;
            case 252: goto L252;
            case 260: goto L260;
            case 271: goto L271;
            case 286: goto L286;
            case 294: goto L294;
            case 306: goto L306;
            case 324: goto L324;
        }
        L0:;
        S[sp++] = V[0];
        S[sp++] = V[1];
        S[sp++] = JVal.I(1);
        _tryPc = 3;
        { var _a1 = ((S[--sp]).i != 0); var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JRecordStore.openRecordStore(_a0, _a1)); }
        { var _v = ((JRecordStore)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.recordStore = _v; }
        S[sp++] = JVal.O(new JByteArrayOutputStream());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 13;
        { var _recv = (JByteArrayOutputStream)S[--sp].o; _recv._init(); }
        V[3] = S[--sp];
        S[sp++] = JVal.O(new JDataOutputStream());
        S[sp] = S[sp - 1]; sp++;
        S[sp++] = V[3];
        _tryPc = 22;
        { var _a0 = ((JByteArrayOutputStream)(S[--sp]).o); var _recv = (JDataOutputStream)S[--sp].o; _recv._init(_a0); }
        V[4] = S[--sp];
        S[sp++] = V[2];
        if (S[--sp].i != 0) goto L56;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_hp)); }
        S[sp++] = JVal.I(1000);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.mp)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        V[5] = S[--sp];
        S[sp++] = V[4];
        S[sp++] = V[5];
        _tryPc = 50;
        { var _a0 = (S[--sp]).i; var _recv = (JDataOutputStream)S[--sp].o; _recv.writeInt(_a0); }
        goto L187;
        L56:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L106; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gold)); }
        S[sp++] = JVal.I(1000);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.pt); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(100);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.pt); }
        S[sp++] = JVal.I(1);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_rng)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        V[5] = S[--sp];
        S[sp++] = V[4];
        S[sp++] = V[5];
        _tryPc = 100;
        { var _a0 = (S[--sp]).i; var _recv = (JDataOutputStream)S[--sp].o; _recv.writeInt(_a0); }
        goto L187;
        L106:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L144; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(1000);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        V[5] = S[--sp];
        S[sp++] = V[4];
        S[sp++] = V[5];
        _tryPc = 138;
        { var _a0 = (S[--sp]).i; var _recv = (JDataOutputStream)S[--sp].o; _recv.writeInt(_a0); }
        goto L187;
        L144:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L187; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.game_speed)); }
        S[sp++] = JVal.I(1000);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_speed)); }
        S[sp++] = JVal.I(100);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.vol)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.vib)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        V[5] = S[--sp];
        S[sp++] = V[4];
        S[sp++] = V[5];
        _tryPc = 184;
        { var _a0 = (S[--sp]).i; var _recv = (JDataOutputStream)S[--sp].o; _recv.writeInt(_a0); }
        L187:;
        S[sp++] = V[3];
        _tryPc = 188;
        { var _recv = (JByteArrayOutputStream)S[--sp].o; S[sp++] = JVal.O(_recv.toByteArray()); }
        V[5] = S[--sp];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.recordStore); }
        _tryPc = 197;
        { var _recv = (JRecordStore)S[--sp].o; S[sp++] = JVal.I((int)(_recv.getNumRecords())); }
        if (S[--sp].i != 0) goto L220;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.recordStore); }
        S[sp++] = V[5];
        S[sp++] = JVal.I(0);
        S[sp++] = V[5];
        { var _a = (System.Array)S[--sp].o; S[sp++] = JVal.I(_a.Length); }
        _tryPc = 213;
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((sbyte[])(S[--sp]).o); var _recv = (JRecordStore)S[--sp].o; S[sp++] = JVal.I((int)(_recv.addRecord(_a0, _a1, _a2))); }
        sp--;
        goto L234;
        L220:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.recordStore); }
        S[sp++] = JVal.I(1);
        S[sp++] = V[5];
        S[sp++] = JVal.I(0);
        S[sp++] = V[5];
        { var _a = (System.Array)S[--sp].o; S[sp++] = JVal.I(_a.Length); }
        _tryPc = 231;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = ((sbyte[])(S[--sp]).o); var _a0 = (S[--sp]).i; var _recv = (JRecordStore)S[--sp].o; _recv.setRecord(_a0, _a1, _a2, _a3); }
        L234:;
        goto L242;
        L237:;
        V[6] = S[--sp];
        goto L242;
        L242:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.recordStore); }
        _tryPc = 246;
        { var _recv = (JRecordStore)S[--sp].o; _recv.closeRecordStore(); }
        goto L257;
        L252:;
        V[9] = S[--sp];
        goto L257;
        L257:;
        goto L314;
        L260:;
        V[3] = S[--sp];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.recordStore); }
        _tryPc = 265;
        { var _recv = (JRecordStore)S[--sp].o; _recv.closeRecordStore(); }
        goto L276;
        L271:;
        V[4] = S[--sp];
        goto L276;
        L276:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.recordStore); }
        _tryPc = 280;
        { var _recv = (JRecordStore)S[--sp].o; _recv.closeRecordStore(); }
        goto L291;
        L286:;
        V[9] = S[--sp];
        goto L291;
        L291:;
        goto L328;
        L294:;
        V[7] = S[--sp];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.recordStore); }
        _tryPc = 300;
        { var _recv = (JRecordStore)S[--sp].o; _recv.closeRecordStore(); }
        goto L311;
        L306:;
        V[9] = S[--sp];
        goto L311;
        L311:;
        S[sp++] = V[7];
        _tryPc = 313;
        throw (System.Exception)S[--sp].o;
        L314:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.recordStore); }
        _tryPc = 318;
        { var _recv = (JRecordStore)S[--sp].o; _recv.closeRecordStore(); }
        goto L328;
        L324:;
        V[3] = S[--sp];
        goto L328;
        L328:;
        return;
        } catch (System.Exception _ex) {
            if (_tryPc >= 193 && _tryPc < 234) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 237; continue; }
            if (_tryPc >= 0 && _tryPc < 242) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 260; continue; }
            if (_tryPc >= 261 && _tryPc < 268) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 271; continue; }
            if (_tryPc >= 0 && _tryPc < 242) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 294; continue; }
            if (_tryPc >= 260 && _tryPc < 276) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 294; continue; }
            if (_tryPc >= 294 && _tryPc < 296) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 294; continue; }
            if (_tryPc >= 296 && _tryPc < 303) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 306; continue; }
            if (_tryPc >= 276 && _tryPc < 283) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 286; continue; }
            if (_tryPc >= 242 && _tryPc < 249) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 252; continue; }
            if (_tryPc >= 314 && _tryPc < 321) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 324; continue; }
            throw;
        }
        }
    }

    public void printStage(string p0, int p1)
    {
        JVal[] S = new JVal[6];
        JVal[] V = new JVal[10];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.O(p0);
        V[2] = JVal.I((int)(p1));
        int _nextPc = 0;
        int _tryPc = 0;
        while (true) {
        try {
        switch (_nextPc) {
            case 0: goto L0;
            case 363: goto L363;
            case 377: goto L377;
            case 385: goto L385;
            case 396: goto L396;
            case 411: goto L411;
            case 419: goto L419;
            case 431: goto L431;
            case 449: goto L449;
        }
        L0:;
        S[sp++] = V[0];
        S[sp++] = V[1];
        S[sp++] = JVal.I(1);
        _tryPc = 3;
        { var _a1 = ((S[--sp]).i != 0); var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JRecordStore.openRecordStore(_a0, _a1)); }
        { var _v = ((JRecordStore)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.recordStore = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.recordStore); }
        _tryPc = 13;
        { var _recv = (JRecordStore)S[--sp].o; S[sp++] = JVal.I((int)(_recv.getNumRecords())); }
        if (S[--sp].i != 0) goto L129;
        S[sp++] = V[2];
        if (S[--sp].i != 0) goto L39;
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_max_hp)); }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_hp = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mp = _v; }
        goto L367;
        L39:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L72; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(20);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.gold = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.pt); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(1);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.pt); }
        S[sp++] = JVal.I(1);
        S[sp++] = JVal.I(1);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_rng = _v; }
        goto L367;
        L72:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L100; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.stage = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.chap = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(3);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(5);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_y = _v; }
        goto L367;
        L100:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L367; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(3);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_speed = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(23);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.game_speed = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.vol = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.vib = _v; }
        goto L367;
        L129:;
        S[sp++] = JVal.O(new JByteArrayInputStream());
        S[sp] = S[sp - 1]; sp++;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.recordStore); }
        S[sp++] = JVal.I(1);
        _tryPc = 138;
        { var _a0 = (S[--sp]).i; var _recv = (JRecordStore)S[--sp].o; S[sp++] = JVal.O(_recv.getRecord(_a0)); }
        _tryPc = 141;
        { var _a0 = ((sbyte[])(S[--sp]).o); var _recv = (JByteArrayInputStream)S[--sp].o; _recv._init(_a0); }
        V[3] = S[--sp];
        S[sp++] = JVal.O(new JDataInputStream());
        S[sp] = S[sp - 1]; sp++;
        S[sp++] = V[3];
        _tryPc = 150;
        { var _a0 = ((JInputStream)(S[--sp]).o); var _recv = (JDataInputStream)S[--sp].o; _recv._init(_a0); }
        V[4] = S[--sp];
        S[sp++] = V[2];
        if (S[--sp].i != 0) goto L189;
        S[sp++] = V[4];
        _tryPc = 161;
        { var _recv = (JDataInputStream)S[--sp].o; S[sp++] = JVal.I((int)(_recv.readInt())); }
        V[5] = S[--sp];
        S[sp++] = V[0];
        S[sp++] = V[5];
        S[sp++] = JVal.I(1000);
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_hp = _v; }
        S[sp++] = V[0];
        S[sp++] = V[5];
        S[sp++] = JVal.I(1000);
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mp = _v; }
        goto L360;
        L189:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L252; }
        S[sp++] = V[4];
        _tryPc = 196;
        { var _recv = (JDataInputStream)S[--sp].o; S[sp++] = JVal.I((int)(_recv.readInt())); }
        V[5] = S[--sp];
        S[sp++] = V[0];
        S[sp++] = V[5];
        S[sp++] = JVal.I(1000);
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.gold = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.pt); }
        S[sp++] = JVal.I(0);
        S[sp++] = V[5];
        S[sp++] = JVal.I(1000);
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        S[sp++] = JVal.I(100);
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.pt); }
        S[sp++] = JVal.I(1);
        S[sp++] = V[5];
        S[sp++] = JVal.I(100);
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        S[sp++] = V[5];
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_rng = _v; }
        goto L360;
        L252:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L304; }
        S[sp++] = V[4];
        _tryPc = 259;
        { var _recv = (JDataInputStream)S[--sp].o; S[sp++] = JVal.I((int)(_recv.readInt())); }
        V[5] = S[--sp];
        S[sp++] = V[0];
        S[sp++] = V[5];
        S[sp++] = JVal.I(1000);
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.stage = _v; }
        S[sp++] = V[0];
        S[sp++] = V[5];
        S[sp++] = JVal.I(1000);
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        S[sp++] = V[0];
        S[sp++] = V[5];
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.chap = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(5);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_y = _v; }
        goto L360;
        L304:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L360; }
        S[sp++] = V[4];
        _tryPc = 311;
        { var _recv = (JDataInputStream)S[--sp].o; S[sp++] = JVal.I((int)(_recv.readInt())); }
        V[5] = S[--sp];
        S[sp++] = V[0];
        S[sp++] = V[5];
        S[sp++] = JVal.I(1000);
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.game_speed = _v; }
        S[sp++] = V[0];
        S[sp++] = V[5];
        S[sp++] = JVal.I(1000);
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        S[sp++] = JVal.I(100);
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_speed = _v; }
        S[sp++] = V[0];
        S[sp++] = V[5];
        S[sp++] = JVal.I(100);
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.vol = _v; }
        S[sp++] = V[0];
        S[sp++] = V[5];
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.vib = _v; }
        L360:;
        goto L367;
        L363:;
        V[3] = S[--sp];
        goto L367;
        L367:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.recordStore); }
        _tryPc = 371;
        { var _recv = (JRecordStore)S[--sp].o; _recv.closeRecordStore(); }
        goto L382;
        L377:;
        V[8] = S[--sp];
        goto L382;
        L382:;
        goto L439;
        L385:;
        V[3] = S[--sp];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.recordStore); }
        _tryPc = 390;
        { var _recv = (JRecordStore)S[--sp].o; _recv.closeRecordStore(); }
        goto L401;
        L396:;
        V[4] = S[--sp];
        goto L401;
        L401:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.recordStore); }
        _tryPc = 405;
        { var _recv = (JRecordStore)S[--sp].o; _recv.closeRecordStore(); }
        goto L416;
        L411:;
        V[8] = S[--sp];
        goto L416;
        L416:;
        goto L453;
        L419:;
        V[6] = S[--sp];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.recordStore); }
        _tryPc = 425;
        { var _recv = (JRecordStore)S[--sp].o; _recv.closeRecordStore(); }
        goto L436;
        L431:;
        V[8] = S[--sp];
        goto L436;
        L436:;
        S[sp++] = V[6];
        _tryPc = 438;
        throw (System.Exception)S[--sp].o;
        L439:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.recordStore); }
        _tryPc = 443;
        { var _recv = (JRecordStore)S[--sp].o; _recv.closeRecordStore(); }
        goto L453;
        L449:;
        V[3] = S[--sp];
        goto L453;
        L453:;
        return;
        } catch (System.Exception _ex) {
            if (_tryPc >= 129 && _tryPc < 360) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 363; continue; }
            if (_tryPc >= 0 && _tryPc < 367) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 385; continue; }
            if (_tryPc >= 386 && _tryPc < 393) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 396; continue; }
            if (_tryPc >= 0 && _tryPc < 367) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 419; continue; }
            if (_tryPc >= 385 && _tryPc < 401) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 419; continue; }
            if (_tryPc >= 419 && _tryPc < 421) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 419; continue; }
            if (_tryPc >= 421 && _tryPc < 428) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 431; continue; }
            if (_tryPc >= 401 && _tryPc < 408) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 411; continue; }
            if (_tryPc >= 367 && _tryPc < 374) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 377; continue; }
            if (_tryPc >= 439 && _tryPc < 446) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 449; continue; }
            throw;
        }
        }
    }

    public void load_img(int p0)
    {
        JVal[] S = new JVal[7];
        JVal[] V = new JVal[4];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.I((int)(p0));
        int _nextPc = 0;
        int _tryPc = 0;
        while (true) {
        try {
        switch (_nextPc) {
            case 0: goto L0;
            case 1556: goto L1556;
        }
        L0:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L177; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/w_box.png");
        _tryPc = 9;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgE_box = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/bim.png");
        _tryPc = 18;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgBim = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new JImage[_n]); }
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgE_att = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(4);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new JImage[_n]); }
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgE = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new JImage[_n]); }
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgDead = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/eff.png");
        _tryPc = 51;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgEff = _v; }
        S[sp++] = JVal.I(0);
        V[2] = S[--sp];
        goto L169;
        L62:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgE); }
        S[sp++] = V[2];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 71;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/w");
        _tryPc = 76;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[2];
        _tryPc = 80;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 85;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 88;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 91;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L166; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgE_att); }
        S[sp++] = V[2];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 109;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/e_att");
        _tryPc = 114;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[2];
        _tryPc = 118;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 123;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 126;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 129;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgDead); }
        S[sp++] = V[2];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 142;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/dead");
        _tryPc = 147;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[2];
        _tryPc = 151;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 156;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 159;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 162;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        L166:;
        V[2].i += 1;
        L169:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L62; }
        goto L1553;
        L177:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(9);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L240; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(3);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new JImage[_n]); }
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgOB = _v; }
        S[sp++] = JVal.I(0);
        V[2] = S[--sp];
        goto L232;
        L196:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOB); }
        S[sp++] = V[2];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 205;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/OB");
        _tryPc = 210;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[2];
        _tryPc = 214;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 219;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 222;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 225;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        V[2].i += 1;
        L232:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L196; }
        goto L1553;
        L240:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(11);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L305; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(16);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new JImage[_n]); }
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgHero = _v; }
        S[sp++] = JVal.I(0);
        V[2] = S[--sp];
        goto L296;
        L260:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgHero); }
        S[sp++] = V[2];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 269;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/hero");
        _tryPc = 274;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[2];
        _tryPc = 278;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 283;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 286;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 289;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        V[2].i += 1;
        L296:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(16);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L260; }
        goto L1553;
        L305:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(100);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L410; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgDD = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgDDD = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_rng)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L371; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new JImage[_n]); }
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgDDD = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgDDD); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.O("/ta0.png");
        _tryPc = 344;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgDDD); }
        S[sp++] = JVal.I(1);
        S[sp++] = JVal.O("/ta1.png");
        _tryPc = 355;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/item1.png");
        _tryPc = 362;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgDD = _v; }
        goto L1553;
        L371:;
        S[sp++] = V[0];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 376;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/item");
        _tryPc = 381;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_rng)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        _tryPc = 390;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 395;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 398;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 401;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgDD = _v; }
        goto L1553;
        L410:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(12);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L580; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new JImage[_n]); }
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgTile = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new JImage[_n]); }
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgDe = _v; }
        S[sp++] = JVal.I(0);
        V[2] = S[--sp];
        goto L571;
        L438:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L497; }
        S[sp++] = V[2];
        S[sp++] = JVal.I(11);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L497; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgTile); }
        S[sp++] = V[2];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 458;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/tile[");
        _tryPc = 463;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        _tryPc = 470;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O("]");
        _tryPc = 475;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[2];
        _tryPc = 479;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 484;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 487;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 490;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        goto L530;
        L497:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgTile); }
        S[sp++] = V[2];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 506;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/tile[0]");
        _tryPc = 511;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[2];
        _tryPc = 515;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 520;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 523;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 526;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        L530:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L568; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgDe); }
        S[sp++] = V[2];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 544;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/de");
        _tryPc = 549;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[2];
        _tryPc = 553;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 558;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 561;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 564;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        L568:;
        V[2].i += 1;
        L571:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(12);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L438; }
        goto L1553;
        L580:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(13);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L844; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(14);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new JImage[_n]); }
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgEnemy = _v; }
        S[sp++] = JVal.I(0);
        V[2] = S[--sp];
        goto L835;
        L600:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(12);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L799; }
        S[sp++] = V[2];
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L707; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L659; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgEnemy); }
        S[sp++] = V[2];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 629;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/enemy[2]");
        _tryPc = 634;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        _tryPc = 641;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 646;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 649;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 652;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        goto L832;
        L659:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgEnemy); }
        S[sp++] = V[2];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 668;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/enemy[");
        _tryPc = 673;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        _tryPc = 680;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O("]");
        _tryPc = 685;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[2];
        _tryPc = 689;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 694;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 697;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 700;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        goto L832;
        L707:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L751; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgEnemy); }
        S[sp++] = V[2];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 724;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/enemy[0]");
        _tryPc = 729;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[2];
        _tryPc = 733;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 738;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 741;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 744;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        goto L832;
        L751:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgEnemy); }
        S[sp++] = V[2];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 760;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/enemy[");
        _tryPc = 765;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        _tryPc = 772;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O("]");
        _tryPc = 777;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[2];
        _tryPc = 781;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 786;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 789;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 792;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        goto L832;
        L799:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgEnemy); }
        S[sp++] = V[2];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 808;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/enemy");
        _tryPc = 813;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[2];
        _tryPc = 817;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 822;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 825;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 828;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        L832:;
        V[2].i += 1;
        L835:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(14);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L600; }
        goto L1553;
        L844:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(20);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L887; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 855;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/pil");
        _tryPc = 860;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.special)); }
        _tryPc = 867;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 872;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 875;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 878;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgPil = _v; }
        goto L1553;
        L887:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(15);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1050; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(7);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new JImage[_n]); }
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgOB = _v; }
        S[sp++] = JVal.I(0);
        V[2] = S[--sp];
        goto L1029;
        L907:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L948; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOB); }
        S[sp++] = V[2];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 921;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/nina");
        _tryPc = 926;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[2];
        _tryPc = 930;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 935;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 938;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 941;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        goto L1026;
        L948:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L991; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOB); }
        S[sp++] = V[2];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 962;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/dog");
        _tryPc = 967;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        _tryPc = 973;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 978;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 981;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 984;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        goto L1026;
        L991:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOB); }
        S[sp++] = V[2];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 1000;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/dem");
        _tryPc = 1005;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        _tryPc = 1011;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 1016;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 1019;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 1022;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        L1026:;
        V[2].i += 1;
        L1029:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L907; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOB); }
        S[sp++] = JVal.I(6);
        S[sp++] = JVal.O("/w4.png");
        _tryPc = 1043;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        goto L1553;
        L1050:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(50);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1122; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/shop.png");
        _tryPc = 1059;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgPT = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(5);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new JImage[_n]); }
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgHero = _v; }
        S[sp++] = JVal.I(0);
        V[2] = S[--sp];
        goto L1114;
        L1078:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgHero); }
        S[sp++] = V[2];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 1087;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/item");
        _tryPc = 1092;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[2];
        _tryPc = 1096;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 1101;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 1104;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 1107;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        V[2].i += 1;
        L1114:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L1078; }
        goto L1553;
        L1122:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1175; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/logo.png");
        _tryPc = 1130;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgLogo = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.menu_mode)); }
        if (S[--sp].i != 0) goto L1155;
        S[sp++] = V[0];
        S[sp++] = JVal.O("/mm.png");
        _tryPc = 1146;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgLL = _v; }
        goto L1553;
        L1155:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.menu_mode)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1553; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/mm1.png");
        _tryPc = 1166;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgLL = _v; }
        goto L1553;
        L1175:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(200);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1501; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(5);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new JImage[_n]); }
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgHero = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(15);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new JImage[_n]); }
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgEnemy = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(5);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new JImage[_n]); }
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgE = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/w_box.png");
        _tryPc = 1210;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgE_box = _v; }
        S[sp++] = JVal.I(0);
        V[2] = S[--sp];
        goto L1493;
        L1221:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgE); }
        S[sp++] = V[2];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 1230;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/w");
        _tryPc = 1235;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[2];
        _tryPc = 1239;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 1244;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 1247;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 1250;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L1364; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgEnemy); }
        S[sp++] = V[2];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 1268;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/nina");
        _tryPc = 1273;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[2];
        _tryPc = 1277;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 1282;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 1285;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 1288;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgEnemy); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(11);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 1304;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/dem");
        _tryPc = 1309;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[2];
        _tryPc = 1313;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 1318;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 1321;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 1324;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgEnemy); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(13);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 1340;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/dog");
        _tryPc = 1345;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[2];
        _tryPc = 1349;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 1354;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 1357;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 1360;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        L1364:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L1479; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgEnemy); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 1380;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/enemy[0]");
        _tryPc = 1385;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[2];
        _tryPc = 1389;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 1394;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 1397;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 1400;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgEnemy); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 1416;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/enemy[0]");
        _tryPc = 1421;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        _tryPc = 1428;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 1433;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 1436;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 1439;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgHero); }
        S[sp++] = V[2];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 1452;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/hero");
        _tryPc = 1457;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[2];
        _tryPc = 1461;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 1466;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 1469;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 1472;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        goto L1490;
        L1479:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgHero); }
        S[sp++] = V[2];
        S[sp++] = JVal.O("/hero15.png");
        _tryPc = 1486;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        L1490:;
        V[2].i += 1;
        L1493:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L1221; }
        goto L1553;
        L1501:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(400);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1520; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/s_menu.png");
        _tryPc = 1511;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgPT = _v; }
        goto L1553;
        L1520:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(-3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1538; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/option.png");
        _tryPc = 1529;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgM_menu = _v; }
        goto L1553;
        L1538:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(-4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1553; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/text10.png");
        _tryPc = 1547;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgM_menu = _v; }
        L1553:;
        goto L1560;
        L1556:;
        V[2] = S[--sp];
        goto L1560;
        L1560:;
        _tryPc = 1560;
        {  JRuntimeHelpers.Gc(); }
        return;
        } catch (System.Exception _ex) {
            if (_tryPc >= 0 && _tryPc < 1553) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 1556; continue; }
            throw;
        }
        }
    }

    public void del_img(int p0)
    {
        JVal[] S = new JVal[4];
        JVal[] V = new JVal[3];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.I((int)(p0));
        S[sp++] = V[1];
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L39; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgE_box = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgE = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgEff = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgBim = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgE_att = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgDead = _v; }
        goto L250;
        L39:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(9);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L53; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgOB = _v; }
        goto L250;
        L53:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(11);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L67; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgHero = _v; }
        goto L250;
        L67:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(100);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L86; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgDD = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgDDD = _v; }
        goto L250;
        L86:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(12);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L105; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgTile = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgDe = _v; }
        goto L250;
        L105:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(13);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L119; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgEnemy = _v; }
        goto L250;
        L119:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(20);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L133; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgPil = _v; }
        goto L250;
        L133:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(15);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L147; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgOB = _v; }
        goto L250;
        L147:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(50);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L166; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgPT = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgHero = _v; }
        goto L250;
        L166:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L184; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgLogo = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgLL = _v; }
        goto L250;
        L184:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(200);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L224; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgHero = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgEnemy = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgHero = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgEnemy = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgE = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgE_box = _v; }
        goto L250;
        L224:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(-100);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L238; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgM_menu = _v; }
        goto L250;
        L238:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(400);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L250; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgPT = _v; }
        L250:;
        {  JRuntimeHelpers.Gc(); }
        return;
    }

    public void draw_mback(JGraphics p0)
    {
        JVal[] S = new JVal[7];
        JVal[] V = new JVal[4];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.O(p0);
        S[sp++] = JVal.I(46);
        V[2] = S[--sp];
        S[sp++] = V[1];
        S[sp++] = JVal.I((int)(15442176));
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(33);
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(239);
        S[sp++] = JVal.I(162);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.drawRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(2);
        S[sp++] = JVal.I(35);
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(235);
        S[sp++] = JVal.I(158);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.drawRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.I((int)(16767590));
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(1);
        S[sp++] = JVal.I(34);
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(237);
        S[sp++] = JVal.I(160);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.drawRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.I((int)(10908416));
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(3);
        S[sp++] = JVal.I(36);
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(234);
        S[sp++] = JVal.I(157);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgM_back); }
        S[sp++] = JVal.I(3);
        S[sp++] = JVal.I(36);
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(20);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgM_back2); }
        S[sp++] = JVal.I(3);
        S[sp++] = JVal.I(187);
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(20);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        if (S[--sp].i >= 0) goto L155;
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(293);
        S[sp++] = JVal.I(240);
        S[sp++] = JVal.I(30);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOk); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_r_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_y)); }
        S[sp++] = JVal.I(24);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L155:;
        return;
    }

    public void init_game()
    {
        JVal[] S = new JVal[6];
        JVal[] V = new JVal[3];
        int sp = 0;
        V[0] = JVal.O(this);
        int _nextPc = 0;
        int _tryPc = 0;
        while (true) {
        try {
        switch (_nextPc) {
            case 0: goto L0;
            case 437: goto L437;
        }
        L0:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L70; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        S[sp++] = JVal.I(130);
        { var _v1 = S[sp - 1]; var _v2 = S[sp - 2]; S[sp - 2] = _v1; S[sp - 1] = _v2; S[sp++] = _v1; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_max_hp = _v; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_hp = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mp = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(20);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.gold = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.pt); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(1);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.pt); }
        S[sp++] = JVal.I(1);
        S[sp++] = JVal.I(1);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.stage = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.chap = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(3);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(5);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_y = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_rng = _v; }
        L70:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.tmp_move = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.auto_move = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.key_pp = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.sadari = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.ing_ss = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.att_d = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_idx = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dem = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_att = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.god = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((string)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.msg = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.state = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.p_mode = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(9);
        _tryPc = 163;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.load_img(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(100);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L303; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_hp)); }
        S[sp++] = JVal.I(25);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L190; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(30);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_hp = _v; }
        L190:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        if (S[--sp].i != 0) goto L204;
        S[sp++] = V[0];
        S[sp++] = JVal.I(130);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_max_hp = _v; }
        L204:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L218; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(95);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_max_hp = _v; }
        L218:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L232; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(80);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_max_hp = _v; }
        L232:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L251; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_max_hp)); }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_hp = _v; }
        goto L270;
        L251:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_hp)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_max_hp)); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L270; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_max_hp)); }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_hp = _v; }
        L270:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(10);
        _tryPc = 273;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.load_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(100);
        _tryPc = 279;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.load_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(11);
        _tryPc = 285;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.load_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        _tryPc = 291;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.load_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(13);
        _tryPc = 297;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.load_img(_a0); }
        goto L388;
        L303:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        if (S[--sp].i != 0) goto L316;
        S[sp++] = V[0];
        S[sp++] = JVal.I(125);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_max_hp = _v; }
        L316:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L330; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(90);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_max_hp = _v; }
        L330:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L344; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(75);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_max_hp = _v; }
        L344:;
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_max_hp)); }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_hp = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.stage = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(5);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_y = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("a");
        S[sp++] = JVal.I(0);
        _tryPc = 371;
        { var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.addStage(_a0, _a1); }
        S[sp++] = V[0];
        S[sp++] = JVal.O("b");
        S[sp++] = JVal.I(1);
        _tryPc = 378;
        { var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.addStage(_a0, _a1); }
        S[sp++] = V[0];
        S[sp++] = JVal.O("c");
        S[sp++] = JVal.I(2);
        _tryPc = 385;
        { var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.addStage(_a0, _a1); }
        L388:;
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_rng)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_dem = _v; }
        S[sp++] = V[0];
        _tryPc = 403;
        { var _recv = (GameScreen)S[--sp].o; _recv.init_en(); }
        S[sp++] = V[0];
        _tryPc = 407;
        { var _recv = (GameScreen)S[--sp].o; _recv.init_ob(); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(240);
        S[sp++] = JVal.I(256);
        _tryPc = 417;
        { var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; S[sp++] = JVal.O(JImage.createImage(_a0, _a1)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgBuf = _v; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgBuf); }
        _tryPc = 428;
        { var _recv = (JImage)S[--sp].o; S[sp++] = JVal.O(_recv.getGraphics()); }
        { var _v = ((JGraphics)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.buf_g = _v; }
        goto L441;
        L437:;
        V[1] = S[--sp];
        goto L441;
        L441:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(8);
        S[sp++] = JVal.I(8);
        _tryPc = 446;
        { var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.make_map(_a0, _a1); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(8);
        S[sp++] = JVal.I(8);
        _tryPc = 454;
        { var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.make_buf(_a0, _a1); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(10);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.game_on = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_idx = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        return;
        } catch (System.Exception _ex) {
            if (_tryPc >= 410 && _tryPc < 434) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 437; continue; }
            throw;
        }
        }
    }

    public void load_sn(int p0)
    {
        JVal[] S = new JVal[7];
        JVal[] V = new JVal[9];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.I((int)(p0));
        S[sp++] = V[0];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.sn_m); }
        S[sp++] = JVal.I(3);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { var _a0 = (S[--sp]).i; S[sp++] = JVal.O(_a0.ToString()); }
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".sn");
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        S[sp++] = JVal.I(2048);
        { var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_recv.get_bytes(_a0, _a1)); }
        V[2] = S[--sp];
        S[sp++] = JVal.O(null);
        S[sp] = S[sp - 1]; sp++;
        S[sp++] = V[2];
        { var _a0 = (sbyte[])S[--sp].o; sp--; S[sp - 1] = JVal.O(JRuntimeHelpers.BytesToString(_a0)); }
        V[3] = S[--sp];
        S[sp++] = JVal.O(null);
        V[2] = S[--sp];
        S[sp++] = V[3];
        { var _recv = (string)S[--sp].o; S[sp++] = JVal.I((int)(_recv.Length)); }
        { int _n = S[--sp].i; S[sp++] = JVal.O(new char[_n]); }
        V[4] = S[--sp];
        S[sp++] = V[3];
        { var _recv = (string)S[--sp].o; S[sp++] = JVal.O(_recv.ToCharArray()); }
        V[4] = S[--sp];
        S[sp++] = V[0];
        S[sp++] = JVal.I(17);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new string[_n]); }
        { var _v = ((string[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.strSN = _v; }
        S[sp++] = JVal.I(0);
        V[5] = S[--sp];
        S[sp++] = JVal.I(0);
        V[6] = S[--sp];
        S[sp++] = JVal.I(0);
        V[7] = S[--sp];
        goto L118;
        L81:;
        S[sp++] = V[4];
        S[sp++] = V[7];
        { int _i = S[--sp].i; var _a = (char[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(64);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L115; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.strSN); }
        S[sp++] = V[6];
        S[sp++] = V[3];
        S[sp++] = V[5];
        S[sp++] = V[7];
        { var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (string)S[--sp].o; S[sp++] = JVal.O(_recv.Substring(_a0, _a1 - _a0)); }
        { var _v = S[--sp].o; int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; _a.SetValue(_v, _i); }
        S[sp++] = V[7];
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        V[5] = S[--sp];
        V[6].i += 1;
        L115:;
        V[7].i += 1;
        L118:;
        S[sp++] = V[7];
        S[sp++] = V[3];
        { var _recv = (string)S[--sp].o; S[sp++] = JVal.I((int)(_recv.Length)); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L81; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.strSN); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.I((int)(int.Parse(_a0.Trim()))); }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        return;
    }

    public void init_en()
    {
        JVal[] S = new JVal[9];
        JVal[] V = new JVal[4];
        int sp = 0;
        V[0] = JVal.O(this);
        S[sp++] = V[0];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _a0 = (S[--sp]).i; S[sp++] = JVal.O(_a0.ToString()); }
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O("[");
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O("].en");
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        S[sp++] = JVal.I(60);
        { var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_recv.get_bytes(_a0, _a1)); }
        V[1] = S[--sp];
        S[sp++] = JVal.I(0);
        V[2] = S[--sp];
        goto L310;
        L55:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_k); }
        S[sp++] = V[2];
        S[sp++] = V[1];
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(48);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_k); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L95; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_rng); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(6);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L112;
        L95:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_k); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i != 0) goto L112;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_rng); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(15);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L112:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.ai_class); }
        S[sp++] = V[2];
        S[sp++] = V[1];
        S[sp++] = V[2];
        S[sp++] = JVal.I(12);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(48);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_stage); }
        S[sp++] = V[2];
        S[sp++] = V[1];
        S[sp++] = V[2];
        S[sp++] = JVal.I(24);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(48);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[2];
        S[sp++] = V[1];
        S[sp++] = V[2];
        S[sp++] = JVal.I(36);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(48);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[2];
        S[sp++] = V[1];
        S[sp++] = V[2];
        S[sp++] = JVal.I(48);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(48);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_ai_time); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(2);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att_time); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_ai); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y_gap); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_ai_time); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_tt); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo_stop); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_x); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_y); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_hp); }
        S[sp++] = V[2];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_max_hp); }
        S[sp++] = V[2];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        S[sp++] = JVal.I(23);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(30);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_k); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v1 = S[sp - 1]; var _v2 = S[sp - 2]; var _v3 = S[sp - 3]; S[sp - 3] = _v1; S[sp - 2] = _v3; S[sp - 1] = _v2; S[sp++] = _v1; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        V[2].i += 1;
        L310:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L55; }
        return;
    }

    public void init_ob()
    {
        JVal[] S = new JVal[7];
        JVal[] V = new JVal[4];
        int sp = 0;
        V[0] = JVal.O(this);
        S[sp++] = V[0];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O("[");
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O("].ob");
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        S[sp++] = JVal.I(36);
        { var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_recv.get_bytes(_a0, _a1)); }
        V[1] = S[--sp];
        S[sp++] = V[0];
        S[sp++] = JVal.I(8);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        { var _v = ((int[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.o_x = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(8);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        { var _v = ((int[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.o_y = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(8);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        { var _v = ((int[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.o_k = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(8);
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        { var _v = ((int[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.o_st = _v; }
        S[sp++] = JVal.I(0);
        V[2] = S[--sp];
        goto L164;
        L84:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L104; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.sn_m); }
        S[sp++] = V[2];
        S[sp++] = V[1];
        S[sp++] = V[2];
        S[sp++] = JVal.I(32);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(48);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L104:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.o_x); }
        S[sp++] = V[2];
        S[sp++] = V[1];
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(48);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.o_y); }
        S[sp++] = V[2];
        S[sp++] = V[1];
        S[sp++] = V[2];
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(48);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.o_k); }
        S[sp++] = V[2];
        S[sp++] = V[1];
        S[sp++] = V[2];
        S[sp++] = JVal.I(16);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(48);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.o_st); }
        S[sp++] = V[2];
        S[sp++] = V[1];
        S[sp++] = V[2];
        S[sp++] = JVal.I(24);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(48);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        V[2].i += 1;
        L164:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L84; }
        return;
    }

    public sbyte[] get_bytes(string p0, int p1)
    {
        JVal[] S = new JVal[5];
        JVal[] V = new JVal[5];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.O(p0);
        V[2] = JVal.I((int)(p1));
        int _nextPc = 0;
        int _tryPc = 0;
        while (true) {
        try {
        switch (_nextPc) {
            case 0: goto L0;
            case 49: goto L49;
        }
        L0:;
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((sbyte[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.t_byte = _v; }
        S[sp++] = V[0];
        S[sp++] = V[2];
        { int _n = S[--sp].i; S[sp++] = JVal.O(new sbyte[_n]); }
        { var _v = ((sbyte[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.t_byte = _v; }
        S[sp++] = V[0];
        _tryPc = 13;
        { var _recv = (object)S[--sp].o; S[sp++] = JVal.O(JClass.Instance); }
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 20;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/");
        _tryPc = 25;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[1];
        _tryPc = 29;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 32;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 35;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JClass)S[--sp].o; S[sp++] = JVal.O(_recv.getResourceAsStream(_a0)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.t_byte); }
        _tryPc = 42;
        { var _a0 = ((sbyte[])(S[--sp]).o); var _recv = (JInputStream)S[--sp].o; S[sp++] = JVal.I((int)(_recv.read(_a0))); }
        sp--;
        goto L53;
        L49:;
        V[3] = S[--sp];
        goto L53;
        L53:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.t_byte); }
        return ((sbyte[])(S[--sp]).o);
        } catch (System.Exception _ex) {
            if (_tryPc >= 12 && _tryPc < 46) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 49; continue; }
            throw;
        }
        }
    }

    public void make_map(int p0, int p1)
    {
        JVal[] S = new JVal[6];
        JVal[] V = new JVal[9];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.I((int)(p0));
        V[2] = JVal.I((int)(p1));
        {  JRuntimeHelpers.Gc(); }
        S[sp++] = JVal.O(null);
        V[3] = S[--sp];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(100);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L25; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        { var _a0 = (S[--sp]).i; S[sp++] = JVal.O(_a0.ToString()); }
        V[3] = S[--sp];
        goto L254;
        L25:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L74; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L74; }
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(9);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O("[0]");
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        V[3] = S[--sp];
        goto L254;
        L74:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L122; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L122; }
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O("[0]");
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        V[3] = S[--sp];
        goto L254;
        L122:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L170; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L170; }
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O("[1]");
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        V[3] = S[--sp];
        goto L254;
        L170:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L219; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L219; }
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O("[1]");
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        V[3] = S[--sp];
        goto L254;
        L219:;
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O("[");
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O("]");
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        V[3] = S[--sp];
        L254:;
        S[sp++] = V[0];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = V[3];
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".map");
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        S[sp++] = JVal.I(64);
        { var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_recv.get_bytes(_a0, _a1)); }
        V[4] = S[--sp];
        S[sp++] = V[0];
        S[sp++] = V[1];
        S[sp++] = V[2];
        { int _d1 = S[--sp].i; int _d0 = S[--sp].i; var _arr = new sbyte[_d0][]; for (int _k = 0; _k < _d0; _k++) _arr[_k] = new sbyte[_d1]; S[sp++] = JVal.O(_arr); }
        { var _v = ((sbyte[][])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.map = _v; }
        S[sp++] = JVal.I(0);
        V[5] = S[--sp];
        S[sp++] = JVal.I(0);
        V[6] = S[--sp];
        S[sp++] = JVal.I(0);
        V[7] = S[--sp];
        goto L338;
        L303:;
        S[sp++] = V[7];
        if (S[--sp].i == 0) goto L318;
        S[sp++] = V[7];
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        if (S[--sp].i != 0) goto L318;
        V[6].i += 1;
        L318:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.map); }
        S[sp++] = V[6];
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[7];
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        S[sp++] = V[4];
        S[sp++] = V[7];
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { sbyte _v = (sbyte)S[--sp].i; int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; _a[_i] = _v; }
        V[7].i += 1;
        L338:;
        S[sp++] = V[7];
        S[sp++] = V[2];
        S[sp++] = V[1];
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L303; }
        return;
    }

    public void make_buf(int p0, int p1)
    {
        JVal[] S = new JVal[7];
        JVal[] V = new JVal[8];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.I((int)(p0));
        V[2] = JVal.I((int)(p1));
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.buf_g); }
        S[sp++] = JVal.I((int)(8304127));
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.buf_g); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(240);
        S[sp++] = JVal.I(256);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = JVal.I(0);
        V[3] = S[--sp];
        S[sp++] = JVal.I(0);
        V[4] = S[--sp];
        goto L466;
        L33:;
        S[sp++] = JVal.I(0);
        V[5] = S[--sp];
        goto L457;
        L39:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.map); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[5];
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        V[6] = S[--sp];
        S[sp++] = V[6];
        S[sp++] = JVal.I(65);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L454; }
        S[sp++] = V[6];
        S[sp++] = JVal.I(49);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L155; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.map); }
        S[sp++] = V[4];
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[5];
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(54);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L116; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.map); }
        S[sp++] = V[4];
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[5];
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(53);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L116; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.map); }
        S[sp++] = V[4];
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[5];
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(55);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L155; }
        L116:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.buf_g); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgTile); }
        S[sp++] = JVal.I(5);
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[5];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[4];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(20);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L155:;
        S[sp++] = V[6];
        S[sp++] = JVal.I(53);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L240; }
        S[sp++] = V[5];
        if (S[--sp].i == 0) goto L240;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.map); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[5];
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(65);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L240; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.map); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[5];
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(62);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L240; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.buf_g); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgTile); }
        S[sp++] = JVal.I(5);
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[5];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[4];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(20);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L240:;
        S[sp++] = V[6];
        S[sp++] = JVal.I(55);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L254; }
        S[sp++] = V[6];
        S[sp++] = JVal.I(51);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L334; }
        L254:;
        S[sp++] = V[5];
        S[sp++] = JVal.I(7);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L334; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.map); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[5];
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(65);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L334; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.map); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[5];
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(62);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L334; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.buf_g); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgTile); }
        S[sp++] = JVal.I(5);
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[5];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[4];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(20);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L334:;
        S[sp++] = V[6];
        S[sp++] = JVal.I(56);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L401; }
        S[sp++] = V[6];
        S[sp++] = JVal.I(59);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L401; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.buf_g); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgDe); }
        S[sp++] = V[6];
        S[sp++] = JVal.I(57);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[5];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(9);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[4];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(18);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(20);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = JVal.I(57);
        V[6] = S[--sp];
        L401:;
        S[sp++] = V[6];
        S[sp++] = JVal.I(59);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L411; }
        V[6].i += -2;
        L411:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.buf_g); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgTile); }
        S[sp++] = V[6];
        S[sp++] = JVal.I(49);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[5];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[4];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(20);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L454:;
        V[5].i += 1;
        L457:;
        S[sp++] = V[5];
        S[sp++] = V[2];
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L39; }
        V[4].i += 1;
        L466:;
        S[sp++] = V[4];
        S[sp++] = V[1];
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L33; }
        S[sp++] = JVal.I(0);
        V[5] = S[--sp];
        goto L710;
        L478:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.map); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[5];
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        V[6] = S[--sp];
        S[sp++] = V[6];
        S[sp++] = JVal.I(65);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L707; }
        S[sp++] = V[6];
        S[sp++] = JVal.I(62);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L707; }
        S[sp++] = V[6];
        S[sp++] = JVal.I(53);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L578; }
        S[sp++] = V[5];
        if (S[--sp].i == 0) goto L578;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.map); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[5];
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(65);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L578; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.map); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[5];
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(62);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L578; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.buf_g); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgTile); }
        S[sp++] = JVal.I(5);
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[5];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        S[sp++] = JVal.I(20);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L578:;
        S[sp++] = V[6];
        S[sp++] = JVal.I(55);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L592; }
        S[sp++] = V[6];
        S[sp++] = JVal.I(51);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L662; }
        L592:;
        S[sp++] = V[5];
        S[sp++] = JVal.I(7);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L662; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.map); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[5];
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(65);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L662; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.map); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[5];
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(62);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L662; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.buf_g); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgTile); }
        S[sp++] = JVal.I(5);
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[5];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        S[sp++] = JVal.I(20);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L662:;
        S[sp++] = V[6];
        S[sp++] = JVal.I(59);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L672; }
        V[6].i += -2;
        L672:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.buf_g); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgTile); }
        S[sp++] = V[6];
        S[sp++] = JVal.I(49);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[5];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        S[sp++] = JVal.I(36);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L707:;
        V[5].i += 1;
        L710:;
        S[sp++] = V[5];
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L478; }
        return;
    }

    public void make_map2()
    {
        JVal[] S = new JVal[6];
        JVal[] V = new JVal[7];
        int sp = 0;
        V[0] = JVal.O(this);
        {  JRuntimeHelpers.Gc(); }
        S[sp++] = JVal.O(null);
        V[1] = S[--sp];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(100);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L25; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        { var _a0 = (S[--sp]).i; S[sp++] = JVal.O(_a0.ToString()); }
        V[1] = S[--sp];
        goto L254;
        L25:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L74; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L74; }
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(9);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O("[0]");
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        V[1] = S[--sp];
        goto L254;
        L74:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L122; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L122; }
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O("[0]");
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        V[1] = S[--sp];
        goto L254;
        L122:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L170; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L170; }
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O("[1]");
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        V[1] = S[--sp];
        goto L254;
        L170:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L219; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L219; }
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O("[1]");
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        V[1] = S[--sp];
        goto L254;
        L219:;
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O("[");
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O("]");
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        V[1] = S[--sp];
        L254:;
        S[sp++] = V[0];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = V[1];
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".map");
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        S[sp++] = JVal.I(90);
        { var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_recv.get_bytes(_a0, _a1)); }
        V[2] = S[--sp];
        S[sp++] = V[0];
        S[sp++] = JVal.I(10);
        S[sp++] = JVal.I(9);
        { int _d1 = S[--sp].i; int _d0 = S[--sp].i; var _arr = new sbyte[_d0][]; for (int _k = 0; _k < _d0; _k++) _arr[_k] = new sbyte[_d1]; S[sp++] = JVal.O(_arr); }
        { var _v = ((sbyte[][])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.map = _v; }
        S[sp++] = JVal.I(0);
        V[3] = S[--sp];
        S[sp++] = JVal.I(0);
        V[4] = S[--sp];
        S[sp++] = JVal.I(0);
        V[5] = S[--sp];
        goto L339;
        L303:;
        S[sp++] = V[5];
        if (S[--sp].i == 0) goto L319;
        S[sp++] = V[5];
        S[sp++] = JVal.I(9);
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        if (S[--sp].i != 0) goto L319;
        V[4].i += 1;
        L319:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.map); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[5];
        S[sp++] = JVal.I(9);
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        S[sp++] = V[2];
        S[sp++] = V[5];
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { sbyte _v = (sbyte)S[--sp].i; int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; _a[_i] = _v; }
        V[5].i += 1;
        L339:;
        S[sp++] = V[5];
        S[sp++] = JVal.I(90);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L303; }
        return;
    }

    public void make_buf2()
    {
        JVal[] S = new JVal[7];
        JVal[] V = new JVal[6];
        int sp = 0;
        V[0] = JVal.O(this);
        int _nextPc = 0;
        int _tryPc = 0;
        while (true) {
        try {
        switch (_nextPc) {
            case 0: goto L0;
            case 35: goto L35;
        }
        L0:;
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgBuf = _v; }
        _tryPc = 5;
        {  JRuntimeHelpers.Gc(); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(240);
        S[sp++] = JVal.I(320);
        _tryPc = 15;
        { var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; S[sp++] = JVal.O(JImage.createImage(_a0, _a1)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgBuf = _v; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgBuf); }
        _tryPc = 26;
        { var _recv = (JImage)S[--sp].o; S[sp++] = JVal.O(_recv.getGraphics()); }
        { var _v = ((JGraphics)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.buf_g = _v; }
        goto L39;
        L35:;
        V[1] = S[--sp];
        goto L39;
        L39:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.buf_g); }
        S[sp++] = JVal.I((int)(8304127));
        _tryPc = 46;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.buf_g); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(240);
        S[sp++] = JVal.I(200);
        _tryPc = 61;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = JVal.I(0);
        V[1] = S[--sp];
        S[sp++] = JVal.I(0);
        V[2] = S[--sp];
        goto L303;
        L71:;
        S[sp++] = JVal.I(0);
        V[3] = S[--sp];
        goto L294;
        L76:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.map); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[3];
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        V[4] = S[--sp];
        S[sp++] = V[4];
        S[sp++] = JVal.I(65);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L291; }
        S[sp++] = V[4];
        S[sp++] = JVal.I(49);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L180; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.map); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[3];
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(54);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L145; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.map); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[3];
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(53);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L145; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.map); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[3];
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(55);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L180; }
        L145:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.buf_g); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgTile); }
        S[sp++] = JVal.I(5);
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[3];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(11);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[2];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(20);
        _tryPc = 177;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L180:;
        S[sp++] = V[4];
        S[sp++] = JVal.I(56);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L242; }
        S[sp++] = V[4];
        S[sp++] = JVal.I(59);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L242; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.buf_g); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgDe); }
        S[sp++] = V[4];
        S[sp++] = JVal.I(57);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[3];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(11);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[2];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(15);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(20);
        _tryPc = 235;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = JVal.I(57);
        V[4] = S[--sp];
        L242:;
        S[sp++] = V[4];
        S[sp++] = JVal.I(59);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L252; }
        V[4].i += -2;
        L252:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.buf_g); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgTile); }
        S[sp++] = V[4];
        S[sp++] = JVal.I(49);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[3];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(11);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[2];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(20);
        _tryPc = 288;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L291:;
        V[3].i += 1;
        L294:;
        S[sp++] = V[3];
        S[sp++] = JVal.I(9);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L76; }
        V[2].i += 1;
        L303:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L71; }
        return;
        } catch (System.Exception _ex) {
            if (_tryPc >= 8 && _tryPc < 32) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 35; continue; }
            throw;
        }
        }
    }

    public int check_att(int p0, int p1, int p2)
    {
        JVal[] S = new JVal[6];
        JVal[] V = new JVal[6];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.I((int)(p0));
        V[2] = JVal.I((int)(p1));
        V[3] = JVal.I((int)(p2));
        S[sp++] = JVal.I(0);
        V[4] = S[--sp];
        goto L219;
        L6:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_stage); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L216; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_hp); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i <= 0) goto L216;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_k); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(12);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L216; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L216; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L216; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L216; }
        S[sp++] = V[2];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L216; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L124; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(23);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L124; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[4];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[3];
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L124:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[4];
        S[sp++] = V[3];
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_tt); }
        S[sp++] = V[4];
        S[sp++] = JVal.I(-3);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y_gap); }
        S[sp++] = V[4];
        S[sp++] = JVal.I(-3);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(13);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L178; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_hp); }
        S[sp++] = V[4];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_dem)); }
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L189;
        L178:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_hp); }
        S[sp++] = V[4];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L189:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(3);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.MPlay(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_hp); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L214; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_k); }
        S[sp++] = V[4];
        S[sp++] = JVal.I(-10);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L214:;
        S[sp++] = JVal.I(1);
        return (S[--sp]).i;
        L216:;
        V[4].i += 1;
        L219:;
        S[sp++] = V[4];
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L6; }
        S[sp++] = JVal.I(0);
        return (S[--sp]).i;
    }

    public void draw_img(string p0, int p1, int p2, int p3)
    {
        JVal[] S = new JVal[7];
        JVal[] V = new JVal[7];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.O(p0);
        V[2] = JVal.I((int)(p1));
        V[3] = JVal.I((int)(p2));
        V[4] = JVal.I((int)(p3));
        int _nextPc = 0;
        int _tryPc = 0;
        while (true) {
        try {
        switch (_nextPc) {
            case 0: goto L0;
            case 41: goto L41;
        }
        L0:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 8;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/");
        _tryPc = 13;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[1];
        _tryPc = 17;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 22;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 25;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 28;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        S[sp++] = V[2];
        S[sp++] = V[3];
        S[sp++] = V[4];
        _tryPc = 35;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L46;
        L41:;
        V[5] = S[--sp];
        goto L46;
        L46:;
        return;
        } catch (System.Exception _ex) {
            if (_tryPc >= 0 && _tryPc < 38) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 41; continue; }
            throw;
        }
        }
    }

    public void draw_stat()
    {
        JVal[] S = new JVal[7];
        JVal[] V = new JVal[2];
        int sp = 0;
        V[0] = JVal.O(this);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.I((int)(6160384));
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.I(96);
        S[sp++] = JVal.I(271);
        S[sp++] = JVal.I(47);
        S[sp++] = JVal.I(6);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.I(176);
        S[sp++] = JVal.I(271);
        S[sp++] = JVal.I(56);
        S[sp++] = JVal.I(6);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.I((int)(16750239));
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.I(96);
        S[sp++] = JVal.I(271);
        S[sp++] = JVal.I(47);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_hp)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_max_hp)); }
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        S[sp++] = JVal.I(3);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.I((int)(15138898));
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.I(96);
        S[sp++] = JVal.I(274);
        S[sp++] = JVal.I(47);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_hp)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_max_hp)); }
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        S[sp++] = JVal.I(3);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.I((int)(7196662));
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.I(176);
        S[sp++] = JVal.I(271);
        S[sp++] = JVal.I(56);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.mp)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.max_mp)); }
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        S[sp++] = JVal.I(3);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.I((int)(33023));
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.I(176);
        S[sp++] = JVal.I(274);
        S[sp++] = JVal.I(56);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.mp)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.max_mp)); }
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        S[sp++] = JVal.I(3);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgTTT2); }
        S[sp++] = JVal.I(189);
        S[sp++] = JVal.I(265);
        S[sp++] = JVal.I(20);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgTTT2); }
        S[sp++] = JVal.I(208);
        S[sp++] = JVal.I(265);
        S[sp++] = JVal.I(20);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgTTT2); }
        S[sp++] = JVal.I(227);
        S[sp++] = JVal.I(265);
        S[sp++] = JVal.I(20);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.mp)); }
        S[sp++] = JVal.I(32);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L270; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgTTT); }
        S[sp++] = JVal.I(189);
        S[sp++] = JVal.I(265);
        S[sp++] = JVal.I(20);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L270:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.mp)); }
        S[sp++] = JVal.I(65);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L298; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgTTT); }
        S[sp++] = JVal.I(208);
        S[sp++] = JVal.I(265);
        S[sp++] = JVal.I(20);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L298:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.mp)); }
        S[sp++] = JVal.I(98);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L326; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgTTT); }
        S[sp++] = JVal.I(227);
        S[sp++] = JVal.I(265);
        S[sp++] = JVal.I(20);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L326:;
        return;
    }

    public void draw_int(JGraphics p0, int p1, int p2, int p3)
    {
        JVal[] S = new JVal[7];
        JVal[] V = new JVal[9];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.O(p0);
        V[2] = JVal.I((int)(p1));
        V[3] = JVal.I((int)(p2));
        V[4] = JVal.I((int)(p3));
        S[sp++] = JVal.I(0);
        V[5] = S[--sp];
        S[sp++] = V[2];
        S[sp++] = JVal.I(100);
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        if (S[--sp].i <= 0) goto L16;
        S[sp++] = JVal.I(3);
        V[5] = S[--sp];
        goto L32;
        L16:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        if (S[--sp].i <= 0) goto L29;
        S[sp++] = JVal.I(2);
        V[5] = S[--sp];
        goto L32;
        L29:;
        S[sp++] = JVal.I(1);
        V[5] = S[--sp];
        L32:;
        S[sp++] = V[5];
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        V[6] = S[--sp];
        S[sp++] = V[5];
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L74; }
        S[sp++] = V[6];
        S[sp++] = JVal.I(2);
        S[sp++] = V[2];
        S[sp++] = JVal.I(100);
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[6];
        S[sp++] = JVal.I(1);
        S[sp++] = V[2];
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[6];
        S[sp++] = JVal.I(0);
        S[sp++] = V[2];
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L110;
        L74:;
        S[sp++] = V[5];
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L99; }
        S[sp++] = V[6];
        S[sp++] = JVal.I(1);
        S[sp++] = V[2];
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[6];
        S[sp++] = JVal.I(0);
        S[sp++] = V[2];
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L110;
        L99:;
        S[sp++] = V[5];
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L110; }
        S[sp++] = V[6];
        S[sp++] = JVal.I(0);
        S[sp++] = V[2];
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L110:;
        S[sp++] = V[5];
        V[7] = S[--sp];
        goto L191;
        L117:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L156; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgNum); }
        S[sp++] = V[6];
        S[sp++] = V[7];
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[5];
        S[sp++] = V[7];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[3];
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[4];
        S[sp++] = JVal.I(20);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L188;
        L156:;
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgNum); }
        S[sp++] = V[6];
        S[sp++] = V[7];
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[5];
        S[sp++] = V[7];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[3];
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[4];
        S[sp++] = JVal.I(20);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L188:;
        V[7].i += -1;
        L191:;
        S[sp++] = V[7];
        if (S[--sp].i > 0) goto L117;
        return;
    }

    public void find_hero(int p0, int p1, int p2)
    {
        JVal[] S = new JVal[5];
        JVal[] V = new JVal[5];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.I((int)(p0));
        V[2] = JVal.I((int)(p1));
        V[3] = JVal.I((int)(p2));
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L124; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_k); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(12);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L124; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L124; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(12);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L124; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L66; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L88; }
        L66:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i != 0) goto L124;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a > _b) goto L124; }
        L88:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(1);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_ai_time); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(3);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att_time); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(1);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_tt); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(4);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(3);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        return;
        L124:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        return;
    }

    public void nor_ai(int p0, int p1, int p2)
    {
        JVal[] S = new JVal[9];
        JVal[] V = new JVal[8];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.I((int)(p0));
        V[2] = JVal.I((int)(p1));
        V[3] = JVal.I((int)(p2));
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.ai_class); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i == 0) goto L378;
        S[sp++] = V[0];
        S[sp++] = JVal.I(3);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.get_rnd(_a0))); }
        V[4] = S[--sp];
        S[sp++] = V[4];
        if (S[--sp].i != 0) goto L223;
        S[sp++] = V[0];
        S[sp++] = JVal.I(3);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.get_rnd(_a0))); }
        V[5] = S[--sp];
        S[sp++] = V[5];
        if (S[--sp].i != 0) goto L65;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(4);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_ai_time); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_tt); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(30);
        S[sp++] = V[0];
        S[sp++] = JVal.I(6);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.get_rnd(_a0))); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v1 = S[sp - 1]; var _v2 = S[sp - 2]; var _v3 = S[sp - 3]; S[sp - 3] = _v1; S[sp - 2] = _v3; S[sp - 1] = _v2; S[sp++] = _v1; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L213;
        L65:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo_stop); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(7);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L111; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(3);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.get_rnd(_a0))); }
        if (S[--sp].i != 0) goto L101;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(2);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L175;
        L101:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L175;
        L111:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(17);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L150; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(3);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.get_rnd(_a0))); }
        if (S[--sp].i != 0) goto L140;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L175;
        L140:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(2);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L175;
        L150:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.get_rnd(_a0))); }
        if (S[--sp].i != 0) goto L168;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(2);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L175;
        L168:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L175:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(3);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.get_rnd2(_a0))); }
        V[6] = S[--sp];
        S[sp++] = V[6];
        if (S[--sp].i != 0) goto L190;
        S[sp++] = JVal.I(5);
        V[6] = S[--sp];
        L190:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = V[1];
        S[sp++] = V[6];
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_tt); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(5);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_ai_time); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(20);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L213:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L394;
        L223:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(7);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L276; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(3);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.get_rnd(_a0))); }
        if (S[--sp].i != 0) goto L259;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(2);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(2);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L368;
        L259:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(4);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L368;
        L276:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(17);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L329; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(3);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.get_rnd(_a0))); }
        if (S[--sp].i != 0) goto L312;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(4);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L368;
        L312:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(2);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(2);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L368;
        L329:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.get_rnd(_a0))); }
        if (S[--sp].i != 0) goto L354;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(2);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(2);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L368;
        L354:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(4);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L368:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_ai_time); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(5);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L394;
        L378:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i != 0) goto L394;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(4);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L394:;
        return;
    }

    public int collision(int p0)
    {
        JVal[] S = new JVal[5];
        JVal[] V = new JVal[3];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.I((int)(p0));
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L74; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dem)); }
        if (S[--sp].i != 0) goto L364;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L364; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(-2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L364; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L364; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        if (S[--sp].i != 0) goto L364;
        S[sp++] = V[0];
        S[sp++] = V[1];
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.dec_hp(_a0); }
        S[sp++] = JVal.I(1);
        return (S[--sp]).i;
        L74:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L219; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L150; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dem)); }
        if (S[--sp].i != 0) goto L364;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L364; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(-2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L364; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(-13);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L364; }
        S[sp++] = V[0];
        S[sp++] = V[1];
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.dec_hp(_a0); }
        S[sp++] = JVal.I(1);
        return (S[--sp]).i;
        L150:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L364; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dem)); }
        if (S[--sp].i != 0) goto L364;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L364; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(-2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L364; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(-24);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L364; }
        S[sp++] = V[0];
        S[sp++] = V[1];
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.dec_hp(_a0); }
        S[sp++] = JVal.I(1);
        return (S[--sp]).i;
        L219:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L364; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L297; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dem)); }
        if (S[--sp].i != 0) goto L364;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L364; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(-2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L364; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(35);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L364; }
        S[sp++] = V[0];
        S[sp++] = V[1];
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.dec_hp(_a0); }
        S[sp++] = JVal.I(1);
        return (S[--sp]).i;
        L297:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L364; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dem)); }
        if (S[--sp].i != 0) goto L364;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L364; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(-2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L364; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(24);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L364; }
        S[sp++] = V[0];
        S[sp++] = V[1];
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.dec_hp(_a0); }
        S[sp++] = JVal.I(1);
        return (S[--sp]).i;
        L364:;
        S[sp++] = JVal.I(0);
        return (S[--sp]).i;
    }

    public void act_en(int p0)
    {
        JVal[] S = new JVal[6];
        JVal[] V = new JVal[3];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.I((int)(p0));
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L298; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L39; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.ai_class); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i != 0) goto L803;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(4);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L803;
        L39:;
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(2);
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.check_map(_a0, _a1, _a2))); }
        if (S[--sp].i >= 0) goto L131;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.ai_class); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i != 0) goto L78;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(4);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        return;
        L78:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(3);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.get_rnd(_a0))); }
        if (S[--sp].i != 0) goto L106;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L106; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(-1);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L131;
        L106:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_ai); }
        S[sp++] = V[1];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(4);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        return;
        L131:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.ai_class); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i != 0) goto L285;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.god)); }
        S[sp++] = JVal.I(100);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L285; }
        S[sp++] = V[0];
        S[sp++] = V[1];
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.collision(_a0))); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L285; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(4);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L245; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L192; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        L192:;
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(2);
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.check_map(_a0, _a1, _a2))); }
        if (S[--sp].i >= 0) goto L245;
        S[sp++] = V[0];
        S[sp++] = JVal.I(-1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_idx = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L240; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(7);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        L240:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        L245:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L261; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        goto L285;
        L261:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(11);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L285; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(19);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L285; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(10);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        L285:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L803;
        L298:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L598; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(22);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L338; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.ai_class); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i != 0) goto L803;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(2);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L803;
        L338:;
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(2);
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.check_map(_a0, _a1, _a2))); }
        if (S[--sp].i >= 0) goto L431;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.ai_class); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i != 0) goto L377;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(2);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        return;
        L377:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(3);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.get_rnd(_a0))); }
        if (S[--sp].i != 0) goto L406;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L406; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(-2);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L431;
        L406:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_ai); }
        S[sp++] = V[1];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(2);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(2);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        return;
        L431:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.ai_class); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i != 0) goto L585;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.god)); }
        S[sp++] = JVal.I(100);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L585; }
        S[sp++] = V[0];
        S[sp++] = V[1];
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.collision(_a0))); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L585; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(2);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(22);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L545; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L493; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        L493:;
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(2);
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.check_map(_a0, _a1, _a2))); }
        if (S[--sp].i >= 0) goto L545;
        S[sp++] = V[0];
        S[sp++] = JVal.I(-2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_idx = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L540; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(7);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        L540:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        L545:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L561; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        goto L585;
        L561:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(11);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L585; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(19);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L585; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(10);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        L585:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L803;
        L598:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i >= 0) goto L803;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y_gap); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(23);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L727; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y_gap); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[1];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L653; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_stage); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(-1);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        return;
        L653:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(1);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(1);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_tt); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(5);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(2);
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.check_map(_a0, _a1, _a2))); }
        if (S[--sp].i <= 0) goto L706;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L738;
        L706:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y_gap); }
        S[sp++] = V[1];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L738;
        L727:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y_gap); }
        S[sp++] = V[1];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L738:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L771; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L803; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L803;
        L771:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L803; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(23);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L803; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L803:;
        return;
    }

    public void att_hero(int p0)
    {
        JVal[] S = new JVal[6];
        JVal[] V = new JVal[3];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.I((int)(p0));
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att_time); }
        S[sp++] = V[1];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L416; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i != 0) goto L416;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(12);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L416; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L230; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_rng); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L178; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(11);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(4);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(1);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo_stop); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(1);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_x); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_y); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_k); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L158; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(19);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L416;
        L158:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_k); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i != 0) goto L416;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(44);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L416;
        L178:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L416; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(2);
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.check_map(_a0, _a1, _a2))); }
        if (S[--sp].i < 0) goto L416;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(2);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L416;
        L230:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a > _b) goto L416; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_rng); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L367; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(12);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(4);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo_stop); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(1);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_x); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_y); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_k); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L347; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(-19);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L416;
        L347:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_k); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i != 0) goto L416;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(-44);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L416;
        L367:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L416; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(2);
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.check_map(_a0, _a1, _a2))); }
        if (S[--sp].i < 0) goto L416;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[1];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L416:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att_time); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(30);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L470; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L449; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(12);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L470; }
        L449:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att_time); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(3);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L470:;
        return;
    }

    public void check_h(int p0, int p1, int p2, JGraphics p3, int p4)
    {
        JVal[] S = new JVal[6];
        JVal[] V = new JVal[8];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.I((int)(p0));
        V[2] = JVal.I((int)(p1));
        V[3] = JVal.I((int)(p2));
        V[4] = JVal.O(p3);
        V[5] = JVal.I((int)(p4));
        S[sp++] = JVal.I(0);
        V[6] = S[--sp];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dem)); }
        if (S[--sp].i != 0) goto L513;
        S[sp++] = V[2];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L513; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L513; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L112; }
        S[sp++] = V[3];
        if (S[--sp].i <= 0) goto L77;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[3];
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[1];
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L272; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[3];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[1];
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a > _b) goto L272; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(-10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L272; }
        S[sp++] = JVal.I(-2);
        V[6] = S[--sp];
        goto L272;
        L77:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[3];
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[1];
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a > _b) goto L272; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[3];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[1];
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L272; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(-10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L272; }
        S[sp++] = JVal.I(2);
        V[6] = S[--sp];
        goto L272;
        L112:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L198; }
        S[sp++] = V[3];
        if (S[--sp].i <= 0) goto L163;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[3];
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[1];
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L272; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[3];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[1];
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a > _b) goto L272; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(12);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L272; }
        S[sp++] = JVal.I(-2);
        V[6] = S[--sp];
        goto L272;
        L163:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[3];
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[1];
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a > _b) goto L272; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[3];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[1];
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L272; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(12);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L272; }
        S[sp++] = JVal.I(2);
        V[6] = S[--sp];
        goto L272;
        L198:;
        S[sp++] = V[3];
        if (S[--sp].i <= 0) goto L240;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[3];
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[1];
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L272; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[3];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[1];
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a > _b) goto L272; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(-13);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L272; }
        S[sp++] = JVal.I(-2);
        V[6] = S[--sp];
        goto L272;
        L240:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[3];
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[1];
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a > _b) goto L272; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[3];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[1];
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L272; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(-13);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L272; }
        S[sp++] = JVal.I(2);
        V[6] = S[--sp];
        L272:;
        S[sp++] = V[6];
        if (S[--sp].i == 0) goto L513;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_x); }
        S[sp++] = V[5];
        S[sp++] = JVal.I(-10);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.god)); }
        S[sp++] = JVal.I(100);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L513; }
        S[sp++] = V[0];
        S[sp++] = V[5];
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.dec_hp(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L349; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(23);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L349; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L336; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L349; }
        L336:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[6];
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i >>= (_b & 0x1f); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        L349:;
        S[sp++] = V[3];
        if (S[--sp].i <= 0) goto L409;
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(2);
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.check_map(_a0, _a1, _a2))); }
        if (S[--sp].i >= 0) goto L409;
        S[sp++] = V[0];
        S[sp++] = JVal.I(-1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_idx = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L401; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(7);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        L401:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        goto L465;
        L409:;
        S[sp++] = V[3];
        if (S[--sp].i > 0) goto L465;
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(2);
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.check_map(_a0, _a1, _a2))); }
        if (S[--sp].i >= 0) goto L465;
        S[sp++] = V[0];
        S[sp++] = JVal.I(-2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_idx = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L460; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(7);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        L460:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        L465:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L481; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L489; }
        L481:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        goto L513;
        L489:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(11);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L513; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(19);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L513; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(10);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        L513:;
        return;
    }

    public void dec_hp(int p0)
    {
        JVal[] S = new JVal[7];
        JVal[] V = new JVal[4];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.I((int)(p0));
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_k); }
        S[sp++] = V[1];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        V[2] = S[--sp];
        S[sp++] = V[2];
        if (S[--sp].i != 0) goto L25;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_hp)); }
        S[sp++] = JVal.I(15);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_hp = _v; }
        goto L56;
        L25:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L45; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_hp)); }
        S[sp++] = JVal.I(20);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_hp = _v; }
        goto L56;
        L45:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_hp)); }
        S[sp++] = JVal.I(15);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_hp = _v; }
        L56:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgEff); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(6);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dem = _v; }
        S[sp++] = V[0];
        { var _recv = (GameScreen)S[--sp].o; _recv.draw_stat(); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_hp)); }
        if (S[--sp].i > 0) goto L132;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_hp = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(99);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dem = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        L132:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(3);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.MPlay(_a0); }
        return;
    }

    public void draw_pt()
    {
        JVal[] S = new JVal[7];
        JVal[] V = new JVal[2];
        int sp = 0;
        V[0] = JVal.O(this);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.I(0);
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.I(19);
        S[sp++] = JVal.I(268);
        S[sp++] = JVal.I(9);
        S[sp++] = JVal.I(12);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.I(47);
        S[sp++] = JVal.I(268);
        S[sp++] = JVal.I(9);
        S[sp++] = JVal.I(12);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.pt); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(21);
        S[sp++] = JVal.I(270);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JGraphics)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_int(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.pt); }
        S[sp++] = JVal.I(1);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(49);
        S[sp++] = JVal.I(270);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JGraphics)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_int(_a0, _a1, _a2, _a3); }
        return;
    }

    public void draw_ob(JGraphics p0)
    {
        JVal[] S = new JVal[7];
        JVal[] V = new JVal[4];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.O(p0);
        S[sp++] = JVal.I(0);
        V[2] = S[--sp];
        goto L79;
        L5:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.o_st); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L76; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.o_k); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i == 0) goto L76;
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOB); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.o_k); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.o_x); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.o_y); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L76:;
        V[2].i += 1;
        L79:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L5; }
        return;
    }

    public void draw_screen(JGraphics p0)
    {
        JVal[] S = new JVal[8];
        JVal[] V = new JVal[6];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.O(p0);
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgBuf); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(20);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        S[sp++] = V[1];
        { var _a0 = ((JGraphics)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_ob(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dem)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        if (S[--sp].i != 0) goto L85;
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgHero); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_idx)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L197;
        L85:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dem)); }
        S[sp++] = JVal.I(99);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L197; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgHero); }
        S[sp++] = JVal.I(15);
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L197; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(100);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(-100);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.state = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(11);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.MPlay(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1000);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.call_vib(_a0); }
        L197:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.mo_stop)); }
        if (S[--sp].i != 0) goto L232;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_idx)); }
        if (S[--sp].i != 0) goto L219;
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_idx = _v; }
        goto L232;
        L219:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_idx)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L232; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_idx = _v; }
        L232:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.god)); }
        S[sp++] = JVal.I(99);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L496; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_y2)); }
        S[sp++] = JVal.I(-10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L301; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgFF); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_y2)); }
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(9);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L301:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_y1)); }
        S[sp++] = JVal.I(-10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L360; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgFF); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_y1)); }
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L360:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_y2)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_y2 = _v; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_y1)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_y1 = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_y2)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L395; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(-10);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_y2 = _v; }
        L395:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_y1)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L410; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(-10);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_y1 = _v; }
        L410:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.god)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.god = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.god)); }
        S[sp++] = JVal.I(110);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L468; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.god)); }
        S[sp++] = JVal.I(200);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L468; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.god = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.special)); }
        if (S[--sp].i == 0) goto L460;
        S[sp++] = V[0];
        S[sp++] = JVal.I(33);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.state = _v; }
        goto L496;
        L460:;
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgFF = _v; }
        goto L496;
        L468:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.god)); }
        S[sp++] = JVal.I(264);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L496; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.god = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgFF = _v; }
        {  JRuntimeHelpers.Gc(); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.special = _v; }
        L496:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dem)); }
        if (S[--sp].i == 0) goto L522;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dem)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L522; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dem)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dem = _v; }
        L522:;
        S[sp++] = JVal.I(0);
        V[2] = S[--sp];
        goto L2891;
        L527:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_stage); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2485; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_k); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L2485; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(7);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L2485; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_k); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(12);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L648; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgEnemy); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_k); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y_gap); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L714;
        L648:;
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgEnemy); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_k); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y_gap); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L714:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_tt); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i <= 0) goto L962;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i == 0) goto L949;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L874; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgE_box); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(29);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y_gap); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L949; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgE); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(35);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y_gap); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L949;
        L874:;
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgE); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(29);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_tt); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y_gap); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L949:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_tt); }
        S[sp++] = V[2];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L1029;
        L962:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_tt); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i >= 0) goto L1029;
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgEff); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y_gap); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_tt); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L1029:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo_stop); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i != 0) goto L1074;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i != 0) goto L1057;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(1);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L1074;
        L1057:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1074; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L1074:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(20);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L1244; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_x); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i <= 0) goto L1178;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_x); }
        S[sp++] = V[2];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgBim); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_x); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_y); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_x); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_y); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(2);
        S[sp++] = V[1];
        S[sp++] = V[2];
        { var _a4 = (S[--sp]).i; var _a3 = ((JGraphics)(S[--sp]).o); var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.check_h(_a0, _a1, _a2, _a3, _a4); }
        L1178:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(22);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L1199; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L1854;
        L1199:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(32);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1854; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L1227; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(1);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L1227:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(2);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo_stop); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L1854;
        L1244:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-20);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L1426; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_x); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(23);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L1360; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_x); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i <= 0) goto L1360;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_x); }
        S[sp++] = V[2];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgBim); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_x); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_y); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_x); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_y); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-2);
        S[sp++] = V[1];
        S[sp++] = V[2];
        { var _a4 = (S[--sp]).i; var _a3 = ((JGraphics)(S[--sp]).o); var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.check_h(_a0, _a1, _a2, _a3, _a4); }
        L1360:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-22);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L1381; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L1854;
        L1381:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-32);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1854; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L1409; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(1);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L1409:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo_stop); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L1854;
        L1426:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(20);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L1645; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i <= 0) goto L1645;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L1476; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L1854;
        L1476:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1517; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L1854; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L1854; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(1);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L1854;
        L1517:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(12);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1545; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(2);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo_stop); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L1854;
        L1545:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(15);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L1854; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(18);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1586; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_x); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_y); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(5);
        S[sp++] = V[1];
        S[sp++] = V[2];
        { var _a4 = (S[--sp]).i; var _a3 = ((JGraphics)(S[--sp]).o); var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.check_h(_a0, _a1, _a2, _a3, _a4); }
        L1586:;
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgE_att); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(20);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y_gap); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L1854;
        L1645:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-20);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L1854; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L1687; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L1854;
        L1687:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1728; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L1854; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L1854; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(1);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L1854;
        L1728:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-12);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1756; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo_stop); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L1854;
        L1756:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-15);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L1854; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-18);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1798; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_x); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_y); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-5);
        S[sp++] = V[1];
        S[sp++] = V[2];
        { var _a4 = (S[--sp]).i; var _a3 = ((JGraphics)(S[--sp]).o); var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.check_h(_a0, _a1, _a2, _a3, _a4); }
        L1798:;
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgE_att); }
        S[sp++] = JVal.I(1);
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(20);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y_gap); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L1854:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y_gap); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i == 0) goto L2024;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L2024; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y_gap); }
        S[sp++] = V[2];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1917; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(23);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L1937; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[2];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L1937;
        L1917:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L1937; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[2];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L1937:;
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(2);
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.check_map(_a0, _a1, _a2))); }
        if (S[--sp].i >= 0) goto L2002;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1978; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(-2);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L1985;
        L1978:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(-1);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L1985:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_tt); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L2017;
        L2002:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_tt); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(2);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(-6);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L2017:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L2024:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L2108; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L2108; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_ai); }
        S[sp++] = V[2];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_ai); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_ai_time); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L2108; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i != 0) goto L2108;
        S[sp++] = V[0];
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(0);
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.find_hero(_a0, _a1, _a2); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i != 0) goto L2108;
        S[sp++] = V[0];
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(0);
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.nor_ai(_a0, _a1, _a2); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_ai); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L2108:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i != 0) goto L2142;
        S[sp++] = V[0];
        S[sp++] = V[2];
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.act_en(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L2888; }
        S[sp++] = V[0];
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(0);
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.find_hero(_a0, _a1, _a2); }
        goto L2888;
        L2142:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i <= 0) goto L2169;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_dir); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L2888; }
        S[sp++] = V[0];
        S[sp++] = V[2];
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.att_hero(_a0); }
        goto L2888;
        L2169:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[2];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[1];
        S[sp++] = JVal.I((int)(16776960));
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(11);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(45);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(23);
        S[sp++] = JVal.I(5);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.I((int)(14211584));
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(11);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(42);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(23);
        S[sp++] = JVal.I(2);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.I((int)(16711680));
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(11);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(45);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(23);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_hp); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_max_hp); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        S[sp++] = JVal.I(5);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.I((int)(13893632));
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(11);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(42);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(23);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_hp); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_max_hp); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        S[sp++] = JVal.I(2);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(11);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(45);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(23);
        S[sp++] = JVal.I(5);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.drawRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2888; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(1);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L2888;
        L2485:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_k); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L2675; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i == 0) goto L2888;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L2538; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(2);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L2538:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_stage); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L2613; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[2];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L2888; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(23);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(2);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_stage); }
        S[sp++] = V[2];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L2888;
        L2613:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[2];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(22);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L2888; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(1);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_w_dir); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_stage); }
        S[sp++] = V[2];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L2888;
        L2675:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_k); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i >= 0) goto L2888;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_stage); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i <= 0) goto L2888;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_k); }
        S[sp++] = V[2];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_k); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-7);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L2771; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgDead); }
        S[sp++] = JVal.I(1);
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(11);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y_gap); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L2888;
        L2771:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_k); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L2888; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgDead); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(11);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y_gap); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_k); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2888; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_stage); }
        S[sp++] = V[2];
        S[sp++] = JVal.I(-1);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.mp)); }
        S[sp++] = JVal.I(7);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mp = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.mp)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.max_mp)); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L2884; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.max_mp)); }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mp = _v; }
        L2884:;
        S[sp++] = V[0];
        { var _recv = (GameScreen)S[--sp].o; _recv.draw_stat(); }
        L2888:;
        V[2].i += 1;
        L2891:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L527; }
        S[sp++] = JVal.I(0);
        V[3] = S[--sp];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_dir)); }
        if (S[--sp].i == 0) goto L3531;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_dir)); }
        if (S[--sp].i <= 0) goto L3137;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_rng)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L3067; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_dir)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L3026; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_x)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_x = _v; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_y)); }
        S[sp++] = JVal.I(1);
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.check_att(_a0, _a1, _a2))); }
        V[4] = S[--sp];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_dir)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_rng)); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a > _b) goto L2971; }
        S[sp++] = V[4];
        if (S[--sp].i <= 0) goto L3054;
        L2971:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(10);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_dir = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L3009; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L3009; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(-2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L3009; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        L3009:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(-2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L3054; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        goto L3054;
        L3026:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_x)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_x = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a > _b) goto L3054; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(-1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_dir = _v; }
        L3054:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_dir)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_dir = _v; }
        goto L3355;
        L3067:;
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_y)); }
        S[sp++] = JVal.I(1);
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.check_att(_a0, _a1, _a2))); }
        sp--;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_dir = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L3120; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L3120; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(-2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L3120; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        L3120:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(-2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L3355; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        goto L3355;
        L3137:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_rng)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L3290; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_dir)); }
        S[sp++] = JVal.I(-10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L3249; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_x)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_x = _v; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_y)); }
        S[sp++] = JVal.I(-1);
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.check_att(_a0, _a1, _a2))); }
        V[4] = S[--sp];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_dir)); }
        S[sp - 1].i = -S[sp - 1].i;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_rng)); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a > _b) goto L3196; }
        S[sp++] = V[4];
        if (S[--sp].i <= 0) goto L3277;
        L3196:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(-10);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_dir = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L3233; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L3233; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L3233; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        L3233:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L3277; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        goto L3277;
        L3249:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_x)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_x = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L3277; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_dir = _v; }
        L3277:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_dir)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_dir = _v; }
        goto L3355;
        L3290:;
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_y)); }
        S[sp++] = JVal.I(-1);
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.check_att(_a0, _a1, _a2))); }
        sp--;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_dir = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L3342; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L3342; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L3342; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        L3342:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L3355; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        L3355:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_rng)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L3411; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgDD); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L3531;
        L3411:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        if (S[--sp].i != 0) goto L3472;
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgDDD); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(9);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L3531;
        L3472:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3531; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgDDD); }
        S[sp++] = JVal.I(1);
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(9);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L3531:;
        return;
    }

    public override void paint(JGraphics p0)
    {
        JVal[] S = new JVal[8];
        JVal[] V = new JVal[11];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.O(p0);
        int _nextPc = 0;
        int _tryPc = 0;
        while (true) {
        try {
        switch (_nextPc) {
            case 0: goto L0;
            case 3188: goto L3188;
            case 5456: goto L5456;
            case 8252: goto L8252;
        }
        L0:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L586; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.state)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L212; }
        S[sp++] = V[0];
        S[sp++] = V[1];
        _tryPc = 19;
        { var _a0 = ((JGraphics)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_screen(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.p_mode)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L122; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("ui");
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(256);
        S[sp++] = JVal.I(20);
        _tryPc = 40;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        _tryPc = 45;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(293);
        S[sp++] = JVal.I(240);
        S[sp++] = JVal.I(30);
        _tryPc = 58;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOp); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_r_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_y)); }
        S[sp++] = JVal.I(24);
        _tryPc = 76;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgPause); }
        S[sp++] = JVal.I(5);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_y)); }
        S[sp++] = JVal.I(20);
        _tryPc = 91;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        _tryPc = 95;
        { var _recv = (GameScreen)S[--sp].o; _recv.draw_pt(); }
        S[sp++] = V[0];
        _tryPc = 99;
        { var _recv = (GameScreen)S[--sp].o; _recv.draw_stat(); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.p_mode)); }
        if (S[--sp].i != 0) goto L114;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.state = _v; }
        L114:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.p_mode = _v; }
        _tryPc = 119;
        {  JRuntimeHelpers.Gc(); }
        L122:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.msg); }
        if (S[--sp].o == null) goto L8405;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.I((int)(10842880));
        _tryPc = 136;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(219);
        S[sp++] = JVal.I(240);
        S[sp++] = JVal.I(37);
        _tryPc = 152;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgConCon); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(219);
        S[sp++] = JVal.I(20);
        _tryPc = 169;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.I((int)(16777215));
        _tryPc = 179;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.msg); }
        S[sp++] = JVal.O("shop");
        { var _b = S[--sp].o; var _a = S[--sp].o; if (!ReferenceEquals(_a, _b)) goto L8405; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgIkey); }
        S[sp++] = JVal.I(120);
        S[sp++] = JVal.I(241);
        S[sp++] = JVal.I(3);
        _tryPc = 206;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L8405;
        L212:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.state)); }
        if (S[--sp].i != 0) goto L343;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L250; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("go");
        S[sp++] = JVal.I(104);
        S[sp++] = JVal.I(91);
        S[sp++] = JVal.I(17);
        _tryPc = 247;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        L250:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(7);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L273; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("go");
        S[sp++] = JVal.I(142);
        S[sp++] = JVal.I(123);
        S[sp++] = JVal.I(17);
        _tryPc = 270;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        L273:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(11);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L8405; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.tmp_move = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.auto_move = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.key_pp = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.sadari = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_idx = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dem = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        _tryPc = 332;
        {  JRuntimeHelpers.Gc(); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.state = _v; }
        goto L8405;
        L343:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.state)); }
        S[sp++] = JVal.I(33);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L403; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(20);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        { var _v1 = S[sp - 1]; var _v2 = S[sp - 2]; S[sp - 2] = _v1; S[sp - 1] = _v2; S[sp++] = _v1; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_x1 = _v; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_x = _v; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        { var _v1 = S[sp - 1]; var _v2 = S[sp - 2]; S[sp - 2] = _v1; S[sp - 1] = _v2; S[sp++] = _v1; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_y1 = _v; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_y = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgFF = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(20);
        _tryPc = 392;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.load_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        goto L8405;
        L403:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.state)); }
        S[sp++] = JVal.I(-100);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L551; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        _tryPc = 414;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L470; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(240);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(14);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        _tryPc = 438;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(256);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(14);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(240);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(14);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        _tryPc = 464;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        goto L538;
        L470:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L493; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("game");
        S[sp++] = JVal.I(102);
        S[sp++] = JVal.I(100);
        S[sp++] = JVal.I(3);
        _tryPc = 487;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        goto L538;
        L493:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L519; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("over");
        S[sp++] = JVal.I(138);
        S[sp++] = JVal.I(145);
        S[sp++] = JVal.I(3);
        _tryPc = 513;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        goto L538;
        L519:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(11);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L538; }
        S[sp++] = V[0];
        _tryPc = 529;
        { var _recv = (GameScreen)S[--sp].o; _recv.goto_menu(); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        return;
        L538:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        goto L8405;
        L551:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.state)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L8405; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L8405; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.game_on = _v; }
        goto L8405;
        L586:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(20);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1152; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.special)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L727; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L669; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_x)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_x = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(-1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_dir = _v; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgPil); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_y)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 663;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L840;
        L669:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_x)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_x = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_dir = _v; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgPil); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_y)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 721;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L840;
        L727:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.special)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L840; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_x)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_x = _v; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_x1)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_x1 = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_dir = _v; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgPil); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_y)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 797;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgPil); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_x1)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_y)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tile_size_y)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gg_yy)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 837;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L840:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L8405; }
        S[sp++] = JVal.I(0);
        V[2] = S[--sp];
        S[sp++] = JVal.I(0);
        V[3] = S[--sp];
        goto L1112;
        L856:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_stage); }
        S[sp++] = V[3];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L984; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = V[3];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_y)); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L984; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_k); }
        S[sp++] = V[3];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L984; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_k); }
        S[sp++] = V[3];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(12);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L984; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.special)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L984; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_dir)); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L926; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_dir)); }
        if (S[--sp].i != 0) goto L949;
        L926:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[3];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L949; }
        S[sp++] = JVal.I(-1);
        V[2] = S[--sp];
        S[sp++] = V[0];
        S[sp++] = JVal.I(3);
        _tryPc = 943;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.MPlay(_a0); }
        goto L984;
        L949:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_dir)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L964; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_dir)); }
        if (S[--sp].i != 0) goto L984;
        L964:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[3];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a > _b) goto L984; }
        S[sp++] = JVal.I(1);
        V[2] = S[--sp];
        S[sp++] = V[0];
        S[sp++] = JVal.I(3);
        _tryPc = 981;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.MPlay(_a0); }
        L984:;
        S[sp++] = V[2];
        if (S[--sp].i == 0) goto L1109;
        S[sp++] = V[2];
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1025; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[3];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(23);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L1052; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[3];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y_gap); }
        S[sp++] = V[3];
        S[sp++] = JVal.I(-3);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L1052;
        L1025:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[3];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i <= 0) goto L1052;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[3];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y_gap); }
        S[sp++] = V[3];
        S[sp++] = JVal.I(-3);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L1052:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_att); }
        S[sp++] = V[3];
        S[sp++] = V[2];
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_tt); }
        S[sp++] = V[3];
        S[sp++] = JVal.I(-1);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_hp); }
        S[sp++] = V[3];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.special)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(20);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(31);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_hp); }
        S[sp++] = V[3];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L1107; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_k); }
        S[sp++] = V[3];
        S[sp++] = JVal.I(-10);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L1107:;
        S[sp++] = JVal.I(0);
        V[2] = S[--sp];
        L1109:;
        V[3].i += 1;
        L1112:;
        S[sp++] = V[3];
        S[sp++] = JVal.I(12);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L856; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_dir = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.state = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(20);
        _tryPc = 1131;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        _tryPc = 1135;
        { var _recv = (GameScreen)S[--sp].o; _recv.draw_stat(); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(10);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.special = _v; }
        goto L8405;
        L1152:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1444; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgLogo); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(20);
        _tryPc = 1169;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        _tryPc = 1174;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(293);
        S[sp++] = JVal.I(240);
        S[sp++] = JVal.I(30);
        _tryPc = 1187;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1213; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.game_on = _v; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        L1213:;
        S[sp++] = V[1];
        S[sp++] = JVal.I((int)(13619151));
        _tryPc = 1217;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.menu_mode)); }
        if (S[--sp].i != 0) goto L1324;
        S[sp++] = JVal.I(0);
        V[2] = S[--sp];
        goto L1254;
        L1232:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(152);
        S[sp++] = V[2];
        S[sp++] = JVal.I(23);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(133);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(99);
        S[sp++] = JVal.I(12);
        _tryPc = 1248;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        V[2].i += 1;
        L1254:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L1232; }
        S[sp++] = V[1];
        S[sp++] = JVal.I((int)(16382208));
        _tryPc = 1263;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(152);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(23);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(133);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(99);
        S[sp++] = JVal.I(12);
        _tryPc = 1285;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOk); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_r_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_y)); }
        S[sp++] = JVal.I(24);
        _tryPc = 1303;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgPlay); }
        S[sp++] = JVal.I(5);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_y)); }
        S[sp++] = JVal.I(20);
        _tryPc = 1318;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L1426;
        L1324:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.menu_mode)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1426; }
        S[sp++] = JVal.I(0);
        V[2] = S[--sp];
        goto L1359;
        L1337:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(152);
        S[sp++] = V[2];
        S[sp++] = JVal.I(23);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(133);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(99);
        S[sp++] = JVal.I(12);
        _tryPc = 1353;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        V[2].i += 1;
        L1359:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L1337; }
        S[sp++] = V[1];
        S[sp++] = JVal.I((int)(16382208));
        _tryPc = 1368;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(152);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(23);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(133);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(99);
        S[sp++] = JVal.I(12);
        _tryPc = 1390;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOk); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_r_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_y)); }
        S[sp++] = JVal.I(24);
        _tryPc = 1408;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOp); }
        S[sp++] = JVal.I(5);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_y)); }
        S[sp++] = JVal.I(20);
        _tryPc = 1423;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L1426:;
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgLL); }
        S[sp++] = JVal.I(134);
        S[sp++] = JVal.I(126);
        S[sp++] = JVal.I(20);
        _tryPc = 1438;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L8405;
        L1444:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(100);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1574; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        _tryPc = 1455;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(293);
        S[sp++] = JVal.I(240);
        S[sp++] = JVal.I(30);
        _tryPc = 1468;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        S[sp++] = V[1];
        _tryPc = 1473;
        { var _a0 = ((JGraphics)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_mback(_a0); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgPT); }
        S[sp++] = JVal.I(39);
        S[sp++] = JVal.I(111);
        S[sp++] = JVal.I(20);
        _tryPc = 1487;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgCheck); }
        S[sp++] = JVal.I(19);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(21);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(92);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(20);
        _tryPc = 1509;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.vol)); }
        if (S[--sp].i != 0) goto L1538;
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOff); }
        S[sp++] = JVal.I(157);
        S[sp++] = JVal.I(155);
        S[sp++] = JVal.I(20);
        _tryPc = 1532;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L1553;
        L1538:;
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOn); }
        S[sp++] = JVal.I(118);
        S[sp++] = JVal.I(155);
        S[sp++] = JVal.I(20);
        _tryPc = 1550;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L1553:;
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOk); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_r_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_y)); }
        S[sp++] = JVal.I(24);
        _tryPc = 1568;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L8405;
        L1574:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(51);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2085; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgPT); }
        S[sp++] = JVal.I(120);
        S[sp++] = JVal.I(20);
        S[sp++] = JVal.I(17);
        _tryPc = 1594;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        _tryPc = 1599;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(293);
        S[sp++] = JVal.I(240);
        S[sp++] = JVal.I(30);
        _tryPc = 1612;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.I((int)(16777215));
        _tryPc = 1619;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(163);
        S[sp++] = JVal.I(18);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(65);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(54);
        S[sp++] = JVal.I(16);
        _tryPc = 1640;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.drawRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(32);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(41);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(151);
        S[sp++] = JVal.I(26);
        S[sp++] = JVal.I(26);
        _tryPc = 1661;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOk); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_r_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_y)); }
        S[sp++] = JVal.I(24);
        _tryPc = 1679;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = JVal.I(0);
        V[2] = S[--sp];
        goto L1711;
        L1687:;
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgHero); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = JVal.I(32);
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(54);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(164);
        S[sp++] = JVal.I(3);
        _tryPc = 1705;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        V[2].i += 1;
        L1711:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L1687; }
        S[sp++] = V[0];
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.item_p); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(81);
        S[sp++] = JVal.I(194);
        _tryPc = 1732;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JGraphics)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_int(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gold)); }
        S[sp++] = JVal.I(188);
        S[sp++] = JVal.I(194);
        _tryPc = 1747;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JGraphics)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_int(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        _tryPc = 1751;
        { var _recv = (GameScreen)S[--sp].o; _recv.draw_pt(); }
        S[sp++] = V[1];
        S[sp++] = JVal.I((int)(16777215));
        _tryPc = 1758;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.msg); }
        if (S[--sp].o == null) goto L8405;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.msg); }
        S[sp++] = JVal.O("aaaa");
        { var _b = S[--sp].o; var _a = S[--sp].o; if (!ReferenceEquals(_a, _b)) goto L1794; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("s_txt0");
        S[sp++] = JVal.I(120);
        S[sp++] = JVal.I(225);
        S[sp++] = JVal.I(3);
        _tryPc = 1788;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        goto L2077;
        L1794:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.msg); }
        S[sp++] = JVal.O("bbbb");
        { var _b = S[--sp].o; var _a = S[--sp].o; if (!ReferenceEquals(_a, _b)) goto L1820; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("s_txt1");
        S[sp++] = JVal.I(120);
        S[sp++] = JVal.I(225);
        S[sp++] = JVal.I(3);
        _tryPc = 1814;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        goto L2077;
        L1820:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.msg); }
        S[sp++] = JVal.O("wel");
        { var _b = S[--sp].o; var _a = S[--sp].o; if (!ReferenceEquals(_a, _b)) goto L1846; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("s_txt2");
        S[sp++] = JVal.I(120);
        S[sp++] = JVal.I(225);
        S[sp++] = JVal.I(3);
        _tryPc = 1840;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        goto L2077;
        L1846:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.msg); }
        S[sp++] = JVal.O("ppp");
        { var _b = S[--sp].o; var _a = S[--sp].o; if (!ReferenceEquals(_a, _b)) goto L1872; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("s_txt3");
        S[sp++] = JVal.I(120);
        S[sp++] = JVal.I(225);
        S[sp++] = JVal.I(3);
        _tryPc = 1866;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        goto L2077;
        L1872:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.msg); }
        S[sp++] = JVal.O("not");
        { var _b = S[--sp].o; var _a = S[--sp].o; if (!ReferenceEquals(_a, _b)) goto L1898; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("s_txt4");
        S[sp++] = JVal.I(120);
        S[sp++] = JVal.I(225);
        S[sp++] = JVal.I(3);
        _tryPc = 1892;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        goto L2077;
        L1898:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.msg); }
        S[sp++] = JVal.O("hfull");
        { var _b = S[--sp].o; var _a = S[--sp].o; if (!ReferenceEquals(_a, _b)) goto L1924; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("s_txt5");
        S[sp++] = JVal.I(120);
        S[sp++] = JVal.I(225);
        S[sp++] = JVal.I(3);
        _tryPc = 1918;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        goto L2077;
        L1924:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.msg); }
        S[sp++] = JVal.O("mfull");
        { var _b = S[--sp].o; var _a = S[--sp].o; if (!ReferenceEquals(_a, _b)) goto L1950; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("s_txt6");
        S[sp++] = JVal.I(120);
        S[sp++] = JVal.I(225);
        S[sp++] = JVal.I(3);
        _tryPc = 1944;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        goto L2077;
        L1950:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.msg); }
        S[sp++] = JVal.O("p3r2");
        { var _b = S[--sp].o; var _a = S[--sp].o; if (!ReferenceEquals(_a, _b)) goto L1976; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("s_txt7");
        S[sp++] = JVal.I(120);
        S[sp++] = JVal.I(225);
        S[sp++] = JVal.I(3);
        _tryPc = 1970;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        goto L2077;
        L1976:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.msg); }
        S[sp++] = JVal.O("p5r3");
        { var _b = S[--sp].o; var _a = S[--sp].o; if (!ReferenceEquals(_a, _b)) goto L2002; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("s_txt8");
        S[sp++] = JVal.I(120);
        S[sp++] = JVal.I(225);
        S[sp++] = JVal.I(3);
        _tryPc = 1996;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        goto L2077;
        L2002:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.msg); }
        S[sp++] = JVal.O("p7r4");
        { var _b = S[--sp].o; var _a = S[--sp].o; if (!ReferenceEquals(_a, _b)) goto L2028; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("s_txt9");
        S[sp++] = JVal.I(120);
        S[sp++] = JVal.I(225);
        S[sp++] = JVal.I(3);
        _tryPc = 2022;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        goto L2077;
        L2028:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.msg); }
        S[sp++] = JVal.O("Máu");
        { var _b = S[--sp].o; var _a = S[--sp].o; if (!ReferenceEquals(_a, _b)) goto L2054; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("heal");
        S[sp++] = JVal.I(120);
        S[sp++] = JVal.I(225);
        S[sp++] = JVal.I(3);
        _tryPc = 2048;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        goto L2077;
        L2054:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.msg); }
        S[sp++] = JVal.O("Mana");
        { var _b = S[--sp].o; var _a = S[--sp].o; if (!ReferenceEquals(_a, _b)) goto L2077; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("mana");
        S[sp++] = JVal.I(120);
        S[sp++] = JVal.I(225);
        S[sp++] = JVal.I(3);
        _tryPc = 2074;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        L2077:;
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((string)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.msg = _v; }
        goto L8405;
        L2085:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(77);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2658; }
        S[sp++] = V[0];
        S[sp++] = V[1];
        _tryPc = 2096;
        { var _a0 = ((JGraphics)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_screen(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.b_step)); }
        S[sp++] = JVal.I(1000);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2188; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgBuf); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(20);
        _tryPc = 2118;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        _tryPc = 2123;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(293);
        S[sp++] = JVal.I(240);
        S[sp++] = JVal.I(30);
        _tryPc = 2136;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        S[sp++] = JVal.O("ui");
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(256);
        S[sp++] = JVal.I(20);
        _tryPc = 2149;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOp); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_r_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_y)); }
        S[sp++] = JVal.I(24);
        _tryPc = 2167;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        _tryPc = 2171;
        { var _recv = (GameScreen)S[--sp].o; _recv.draw_pt(); }
        S[sp++] = V[0];
        _tryPc = 2175;
        { var _recv = (GameScreen)S[--sp].o; _recv.draw_stat(); }
        _tryPc = 2178;
        {  JRuntimeHelpers.Gc(); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1001);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.b_step = _v; }
        L2188:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        if (S[--sp].i != 0) goto L2250;
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        _tryPc = 2197;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_y)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(240);
        S[sp++] = JVal.I(50);
        _tryPc = 2213;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOk); }
        S[sp++] = JVal.I(120);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_y)); }
        S[sp++] = JVal.I(17);
        _tryPc = 2229;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgSkip); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_r_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_y)); }
        S[sp++] = JVal.I(24);
        _tryPc = 2247;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L2250:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.strSN); }
        S[sp++] = JVal.I(1);
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        _tryPc = 2256;
        { var _recv = (string)S[--sp].o; S[sp++] = JVal.O(_recv.ToCharArray()); }
        V[2] = S[--sp];
        S[sp++] = V[2];
        { var _a = (System.Array)S[--sp].o; S[sp++] = JVal.I(_a.Length); }
        { int _n = S[--sp].i; S[sp++] = JVal.O(new int[_n]); }
        V[3] = S[--sp];
        S[sp++] = JVal.I(0);
        V[4] = S[--sp];
        goto L2288;
        L2271:;
        S[sp++] = V[3];
        S[sp++] = V[4];
        S[sp++] = V[2];
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (char[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        _tryPc = 2278;
        { var _a0 = ((char)(S[--sp]).i); S[sp++] = JVal.O(_a0.ToString()); }
        _tryPc = 2281;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.I((int)(int.Parse(_a0.Trim()))); }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        V[4].i += 1;
        L2288:;
        S[sp++] = V[4];
        S[sp++] = V[3];
        { var _a = (System.Array)S[--sp].o; S[sp++] = JVal.I(_a.Length); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L2271; }
        S[sp++] = JVal.I(1);
        V[5] = S[--sp];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.strSN); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = JVal.O("|");
        _tryPc = 2312;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (string)S[--sp].o; S[sp++] = JVal.I((int)(_recv.IndexOf(_a0, System.StringComparison.Ordinal))); }
        V[6] = S[--sp];
        S[sp++] = JVal.I(0);
        V[7] = S[--sp];
        S[sp++] = V[6];
        if (S[--sp].i <= 0) goto L2359;
        S[sp++] = JVal.I(2);
        V[5] = S[--sp];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.strSN); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = JVal.O("|");
        S[sp++] = V[6];
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        _tryPc = 2346;
        { var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (string)S[--sp].o; S[sp++] = JVal.I((int)(_recv.IndexOf(_a0, _a1, System.StringComparison.Ordinal))); }
        V[7] = S[--sp];
        S[sp++] = V[7];
        if (S[--sp].i <= 0) goto L2359;
        S[sp++] = JVal.I(3);
        V[5] = S[--sp];
        L2359:;
        S[sp++] = JVal.I(207);
        V[8] = S[--sp];
        S[sp++] = JVal.I(8);
        V[9] = S[--sp];
        S[sp++] = V[1];
        S[sp++] = JVal.I((int)(10842880));
        _tryPc = 2372;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(199);
        S[sp++] = JVal.I(240);
        S[sp++] = JVal.I(57);
        _tryPc = 2385;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgConCon); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(199);
        S[sp++] = JVal.I(20);
        _tryPc = 2399;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[3];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2419; }
        S[sp++] = JVal.I(0);
        V[8] = S[--sp];
        S[sp++] = JVal.I(45);
        V[9] = S[--sp];
        L2419:;
        S[sp++] = V[0];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 2424;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("sn");
        _tryPc = 2430;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[3];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        _tryPc = 2441;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 2444;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        S[sp++] = V[8];
        S[sp++] = JVal.I(256);
        S[sp++] = JVal.I(36);
        _tryPc = 2454;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.I((int)(16777215));
        _tryPc = 2461;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[5];
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2561; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.strSN); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = JVal.I(0);
        S[sp++] = V[6];
        _tryPc = 2485;
        { var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (string)S[--sp].o; S[sp++] = JVal.O(_recv.Substring(_a0, _a1 - _a0)); }
        S[sp++] = V[9];
        S[sp++] = JVal.I(221);
        S[sp++] = JVal.I(20);
        _tryPc = 2495;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawString(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.strSN); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[6];
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[7];
        _tryPc = 2516;
        { var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (string)S[--sp].o; S[sp++] = JVal.O(_recv.Substring(_a0, _a1 - _a0)); }
        S[sp++] = V[9];
        S[sp++] = JVal.I(234);
        S[sp++] = JVal.I(20);
        _tryPc = 2526;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawString(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.strSN); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[7];
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        _tryPc = 2545;
        { var _a0 = (S[--sp]).i; var _recv = (string)S[--sp].o; S[sp++] = JVal.O(_recv.Substring(_a0)); }
        S[sp++] = V[9];
        S[sp++] = JVal.I(247);
        S[sp++] = JVal.I(20);
        _tryPc = 2555;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawString(_a0, _a1, _a2, _a3); }
        goto L8405;
        L2561:;
        S[sp++] = V[5];
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2627; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.strSN); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = JVal.I(0);
        S[sp++] = V[6];
        _tryPc = 2582;
        { var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (string)S[--sp].o; S[sp++] = JVal.O(_recv.Substring(_a0, _a1 - _a0)); }
        S[sp++] = V[9];
        S[sp++] = JVal.I(211);
        S[sp++] = JVal.I(20);
        _tryPc = 2592;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawString(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.strSN); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[6];
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        _tryPc = 2611;
        { var _a0 = (S[--sp]).i; var _recv = (string)S[--sp].o; S[sp++] = JVal.O(_recv.Substring(_a0)); }
        S[sp++] = V[9];
        S[sp++] = JVal.I(229);
        S[sp++] = JVal.I(20);
        _tryPc = 2621;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawString(_a0, _a1, _a2, _a3); }
        goto L8405;
        L2627:;
        S[sp++] = V[5];
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L8405; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.strSN); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[9];
        S[sp++] = JVal.I(220);
        S[sp++] = JVal.I(20);
        _tryPc = 2652;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawString(_a0, _a1, _a2, _a3); }
        goto L8405;
        L2658:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(311);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2691; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("load");
        S[sp++] = JVal.I(120);
        S[sp++] = JVal.I(146);
        S[sp++] = JVal.I(3);
        _tryPc = 2678;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(333);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        goto L8405;
        L2691:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(444);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2748; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(100);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2719; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(110);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        goto L2735;
        L2719:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(200);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2735; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(115);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        L2735:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        _tryPc = 2742;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.MPlay(_a0); }
        goto L8405;
        L2748:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(-2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2871; }
        S[sp++] = V[0];
        S[sp++] = V[1];
        _tryPc = 2759;
        { var _a0 = ((JGraphics)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_mback(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.b_step)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L2806; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 2775;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("help");
        _tryPc = 2781;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.b_step)); }
        _tryPc = 2788;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 2791;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        S[sp++] = JVal.I(35);
        S[sp++] = JVal.I(103);
        S[sp++] = JVal.I(20);
        _tryPc = 2800;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        goto L2839;
        L2806:;
        S[sp++] = V[0];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 2811;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("help");
        _tryPc = 2817;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.b_step)); }
        _tryPc = 2824;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 2827;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        S[sp++] = JVal.I(120);
        S[sp++] = JVal.I(103);
        S[sp++] = JVal.I(17);
        _tryPc = 2836;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        L2839:;
        S[sp++] = V[0];
        S[sp++] = JVal.O("ch1");
        S[sp++] = JVal.I(9);
        S[sp++] = JVal.I(213);
        S[sp++] = JVal.I(20);
        _tryPc = 2850;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        S[sp++] = JVal.O("ch");
        S[sp++] = JVal.I(231);
        S[sp++] = JVal.I(213);
        S[sp++] = JVal.I(24);
        _tryPc = 2865;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        goto L8405;
        L2871:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(-3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3155; }
        S[sp++] = V[0];
        S[sp++] = V[1];
        _tryPc = 2882;
        { var _a0 = ((JGraphics)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_mback(_a0); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgM_menu); }
        S[sp++] = JVal.I(39);
        S[sp++] = JVal.I(102);
        S[sp++] = JVal.I(20);
        _tryPc = 2896;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.vol)); }
        if (S[--sp].i != 0) goto L2924;
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOff); }
        S[sp++] = JVal.I(137);
        S[sp++] = JVal.I(122);
        S[sp++] = JVal.I(20);
        _tryPc = 2918;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L2938;
        L2924:;
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOn); }
        S[sp++] = JVal.I(98);
        S[sp++] = JVal.I(122);
        S[sp++] = JVal.I(20);
        _tryPc = 2935;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L2938:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.vib)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2961; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOn); }
        S[sp++] = JVal.I(98);
        S[sp++] = JVal.I(168);
        S[sp++] = JVal.I(20);
        _tryPc = 2958;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L2961:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.vib)); }
        if (S[--sp].i != 0) goto L2984;
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOff); }
        S[sp++] = JVal.I(137);
        S[sp++] = JVal.I(168);
        S[sp++] = JVal.I(20);
        _tryPc = 2981;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L2984:;
        S[sp++] = JVal.I(0);
        V[2] = S[--sp];
        goto L3040;
        L2989:;
        S[sp++] = V[1];
        S[sp++] = JVal.I((int)(15537243));
        _tryPc = 2993;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = V[2];
        S[sp++] = JVal.I(7);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(126);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(197);
        S[sp++] = JVal.I(4);
        S[sp++] = JVal.I(8);
        _tryPc = 3010;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.I((int)(16754374));
        _tryPc = 3017;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = V[2];
        S[sp++] = JVal.I(7);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(126);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(197);
        S[sp++] = JVal.I(3);
        S[sp++] = JVal.I(6);
        _tryPc = 3034;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        V[2].i += 1;
        L3040:;
        S[sp++] = V[2];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_speed)); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L2989; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_speed)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3065; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(85);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.game_speed = _v; }
        goto L3130;
        L3065:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_speed)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3082; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(67);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.game_speed = _v; }
        goto L3130;
        L3082:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_speed)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3099; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(55);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.game_speed = _v; }
        goto L3130;
        L3099:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_speed)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3116; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(41);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.game_speed = _v; }
        goto L3130;
        L3116:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_speed)); }
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3130; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(27);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.game_speed = _v; }
        L3130:;
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgCheck); }
        S[sp++] = JVal.I(19);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.p_mode)); }
        S[sp++] = JVal.I(46);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(108);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(6);
        _tryPc = 3149;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L8405;
        L3155:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(-4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3192; }
        S[sp++] = V[0];
        S[sp++] = V[1];
        _tryPc = 3166;
        { var _a0 = ((JGraphics)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_mback(_a0); }
        S[sp++] = V[1];
        S[sp++] = JVal.O("/about.png");
        _tryPc = 3173;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        S[sp++] = JVal.I(119);
        S[sp++] = JVal.I(97);
        S[sp++] = JVal.I(17);
        _tryPc = 3182;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L8405;
        L3188:;
        V[2] = S[--sp];
        goto L8405;
        L3192:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(200);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4635; }
        S[sp++] = JVal.I(-26);
        V[2] = S[--sp];
        S[sp++] = JVal.I(-13);
        V[3] = S[--sp];
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgBuf); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(15);
        S[sp++] = JVal.I(20);
        _tryPc = 3218;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        _tryPc = 3223;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(293);
        S[sp++] = JVal.I(240);
        S[sp++] = JVal.I(30);
        _tryPc = 3236;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.I((int)(8304127));
        _tryPc = 3243;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(240);
        S[sp++] = JVal.I(16);
        _tryPc = 3254;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgSkip); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_r_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_y)); }
        S[sp++] = JVal.I(24);
        _tryPc = 3272;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L4252; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L3314; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(0);
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L4252;
        L3314:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(13);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L3341; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(5);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_tt); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(13);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L4252;
        L3341:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(21);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L3361; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_tt); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(16);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L4252;
        L3361:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(29);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L3389; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(6);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_tt); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(13);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L4252;
        L3389:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(34);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L3416; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        goto L4252;
        L3416:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(45);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L3458; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(4);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_idx = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(4);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_tt); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(6);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L4252;
        L3458:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(56);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L3568; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(1);
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgEnemy); }
        S[sp++] = JVal.I(4);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(1);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(93);
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 3517;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgEnemy); }
        S[sp++] = JVal.I(8);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(1);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(44);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(93);
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 3562;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L4252;
        L3568:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(62);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L3683; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgEnemy); }
        S[sp++] = JVal.I(4);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(1);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(93);
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 3617;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgEnemy); }
        S[sp++] = JVal.I(8);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(1);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(44);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(93);
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 3662;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = JVal.I(1);
        S[sp++] = JVal.I(1);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_tt); }
        S[sp++] = JVal.I(1);
        S[sp++] = JVal.I(16);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L4252;
        L3683:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(72);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L3820; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(1);
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(0);
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgEnemy); }
        S[sp++] = JVal.I(2);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(1);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(93);
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 3752;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgEnemy); }
        S[sp++] = JVal.I(6);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(1);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(44);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(93);
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 3797;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = JVal.I(1);
        S[sp++] = JVal.I(1);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_tt); }
        S[sp++] = JVal.I(1);
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L4252;
        L3820:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(77);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L3898; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(2);
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(0);
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgEnemy); }
        S[sp++] = JVal.I(13);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(275);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(93);
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 3892;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L4252;
        L3898:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(83);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L3981; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(2);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_tt); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(7);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgEnemy); }
        S[sp++] = JVal.I(13);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(275);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(93);
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 3975;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L4252;
        L3981:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(90);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L4051; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(3);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgEnemy); }
        S[sp++] = JVal.I(13);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(275);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(93);
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 4045;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L4252;
        L4051:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(96);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L4130; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = JVal.I(1);
        S[sp++] = JVal.I(1);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_tt); }
        S[sp++] = JVal.I(1);
        S[sp++] = JVal.I(4);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgEnemy); }
        S[sp++] = JVal.I(13);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(275);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(93);
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 4124;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L4252;
        L4130:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(118);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L4220; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(0);
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = JVal.I(1);
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgEnemy); }
        S[sp++] = JVal.I(13);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(275);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(93);
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 4214;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L4252;
        L4220:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(200);
        _tryPc = 4224;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.O("load");
        S[sp++] = JVal.I(120);
        S[sp++] = JVal.I(146);
        S[sp++] = JVal.I(3);
        _tryPc = 4237;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(3);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(333);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        L4252:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(118);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L4622; }
        S[sp++] = JVal.I(0);
        V[4] = S[--sp];
        goto L4482;
        L4267:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i == 0) goto L4479;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4339; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgE); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_tt); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(66);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[3];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 4333;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L4479;
        L4339:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4400; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgE); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_tt); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(7);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(63);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[3];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 4384;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_y = _v; }
        goto L4479;
        L4400:;
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgE_box); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_tt); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(63);
        S[sp++] = V[3];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 4426;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L4479; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgE); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_tt); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(57);
        S[sp++] = V[3];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 4476;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L4479:;
        V[4].i += 1;
        L4482:;
        S[sp++] = V[4];
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L4267; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgHero); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_idx)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(93);
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 4518;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgEnemy); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(93);
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 4557;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.mo_stop)); }
        if (S[--sp].i != 0) goto L4587;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_idx)); }
        if (S[--sp].i != 0) goto L4582;
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_idx = _v; }
        goto L4587;
        L4582:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_idx = _v; }
        L4587:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo_stop); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i != 0) goto L4622;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i != 0) goto L4615;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(1);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L4622;
        L4615:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L4622:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        goto L8405;
        L4635:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4788; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgLogo); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(20);
        _tryPc = 4652;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgAw); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(295);
        S[sp++] = JVal.I(20);
        _tryPc = 4666;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4685; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        goto L4690;
        L4685:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        L4690:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(7);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L4704; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        L4704:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L4728; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgE); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = JVal.I(23);
        S[sp++] = JVal.I(22);
        S[sp++] = JVal.I(20);
        _tryPc = 4725;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L4728:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L4753; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgE); }
        S[sp++] = JVal.I(1);
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = JVal.I(54);
        S[sp++] = JVal.I(66);
        S[sp++] = JVal.I(20);
        _tryPc = 4750;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L4753:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L8405; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        if (S[--sp].i != 0) goto L8405;
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgPT); }
        S[sp++] = JVal.I(120);
        S[sp++] = JVal.I(253);
        S[sp++] = JVal.I(17);
        _tryPc = 4782;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L8405;
        L4788:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(110);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L5499; }
        S[sp++] = JVal.I(-26);
        V[2] = S[--sp];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        if (S[--sp].i != 0) goto L4942;
        S[sp++] = V[0];
        S[sp++] = JVal.I(13);
        _tryPc = 4810;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.load_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(15);
        _tryPc = 4816;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.load_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        _tryPc = 4822;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.load_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(-22);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(-9);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(1);
        S[sp++] = JVal.I(-3);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(2);
        S[sp++] = JVal.I(-6);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = JVal.I(2);
        S[sp++] = JVal.I(93);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(3);
        S[sp++] = JVal.I(-25);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(4);
        S[sp++] = JVal.I(21);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = JVal.I(4);
        S[sp++] = JVal.I(44);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_k); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_k); }
        S[sp++] = JVal.I(1);
        S[sp++] = JVal.I(6);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(201);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.stage = _v; }
        S[sp++] = V[0];
        _tryPc = 4932;
        { var _recv = (GameScreen)S[--sp].o; _recv.make_map2(); }
        S[sp++] = V[0];
        _tryPc = 4936;
        { var _recv = (GameScreen)S[--sp].o; _recv.make_buf2(); }
        goto L5486;
        L4942:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(59);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L5421; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgBuf); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(39);
        S[sp++] = JVal.I(20);
        _tryPc = 4961;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.I((int)(8304127));
        _tryPc = 4968;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(240);
        S[sp++] = JVal.I(39);
        _tryPc = 4979;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        _tryPc = 4984;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(293);
        S[sp++] = JVal.I(240);
        S[sp++] = JVal.I(30);
        _tryPc = 4997;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(37);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L5045; }
        S[sp++] = JVal.I(0);
        V[3] = S[--sp];
        goto L5027;
        L5014:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[3];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        V[3].i += 1;
        L5027:;
        S[sp++] = V[3];
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L5014; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        goto L5150;
        L5045:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(43);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L5121; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgE_box); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(12);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(74);
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 5077;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgE); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(12);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(69);
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 5105;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(4);
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L5150;
        L5121:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(60);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L5150; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(3);
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        L5150:;
        S[sp++] = JVal.I(0);
        V[3] = S[--sp];
        goto L5197;
        L5155:;
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgEnemy); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_k); }
        S[sp++] = V[3];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_idx)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = V[3];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(117);
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 5191;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        V[3].i += 1;
        L5197:;
        S[sp++] = V[3];
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L5155; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOB); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_idx)); }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(2);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = JVal.I(2);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(24);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 5238;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOB); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_idx)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(3);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(117);
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 5270;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        if (S[--sp].i != 0) goto L5322;
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOB); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_idx)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(7);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(17);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 5319;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L5322:;
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgHero); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(93);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(24);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 5362;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_idx)); }
        if (S[--sp].i != 0) goto L5380;
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_idx = _v; }
        goto L5385;
        L5380:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_idx = _v; }
        L5385:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.mo_stop)); }
        if (S[--sp].i != 0) goto L5486;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i != 0) goto L5411;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(1);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L5486;
        L5411:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L5486;
        L5421:;
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgBuf = _v; }
        _tryPc = 5426;
        {  JRuntimeHelpers.Gc(); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(240);
        S[sp++] = JVal.I(256);
        _tryPc = 5436;
        { var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; S[sp++] = JVal.O(JImage.createImage(_a0, _a1)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgBuf = _v; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgBuf); }
        _tryPc = 5447;
        { var _recv = (JImage)S[--sp].o; S[sp++] = JVal.O(_recv.getGraphics()); }
        { var _v = ((JGraphics)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.buf_g = _v; }
        goto L5460;
        L5456:;
        V[3] = S[--sp];
        goto L5460;
        L5460:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(15);
        _tryPc = 5463;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.O("load");
        S[sp++] = JVal.I(120);
        S[sp++] = JVal.I(146);
        S[sp++] = JVal.I(3);
        _tryPc = 5476;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(333);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        L5486:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        goto L8405;
        L5499:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(115);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L7844; }
        S[sp++] = JVal.I(-26);
        V[2] = S[--sp];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        if (S[--sp].i != 0) goto L5671;
        S[sp++] = V[0];
        S[sp++] = JVal.I(15);
        _tryPc = 5521;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.load_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(-2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(138);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_x = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(-9);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(1);
        S[sp++] = JVal.I(-3);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(2);
        S[sp++] = JVal.I(21);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = JVal.I(2);
        S[sp++] = JVal.I(45);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(3);
        S[sp++] = JVal.I(-25);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(4);
        S[sp++] = JVal.I(12);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = JVal.I(4);
        S[sp++] = JVal.I(93);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = JVal.I(5);
        S[sp++] = JVal.I(29);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_k); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_k); }
        S[sp++] = JVal.I(1);
        S[sp++] = JVal.I(6);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_hp); }
        S[sp++] = JVal.I(4);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_max_hp); }
        S[sp++] = JVal.I(4);
        S[sp++] = JVal.I(100);
        { var _v1 = S[sp - 1]; var _v2 = S[sp - 2]; var _v3 = S[sp - 3]; S[sp - 3] = _v1; S[sp - 2] = _v3; S[sp - 1] = _v2; S[sp++] = _v1; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(301);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.stage = _v; }
        S[sp++] = V[0];
        _tryPc = 5661;
        { var _recv = (GameScreen)S[--sp].o; _recv.make_map2(); }
        S[sp++] = V[0];
        _tryPc = 5665;
        { var _recv = (GameScreen)S[--sp].o; _recv.make_buf2(); }
        goto L7831;
        L5671:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(170);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L7805; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgBuf); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(39);
        S[sp++] = JVal.I(20);
        _tryPc = 5691;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.I((int)(8304127));
        _tryPc = 5698;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(240);
        S[sp++] = JVal.I(39);
        _tryPc = 5709;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        _tryPc = 5714;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(293);
        S[sp++] = JVal.I(240);
        S[sp++] = JVal.I(30);
        _tryPc = 5727;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L5792; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOB); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_idx)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(24);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 5786;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L6776;
        L5792:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L5860; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(3);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOB); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_idx)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(24);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 5854;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L6776;
        L5860:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(15);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L5955; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(4);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(12);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L5911; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(4);
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_hp); }
        S[sp++] = JVal.I(4);
        S[sp++] = JVal.I(90);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L5911:;
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOB); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_idx)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(24);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 5949;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L6776;
        L5955:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(20);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L6040; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(18);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L5996; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(4);
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_hp); }
        S[sp++] = JVal.I(4);
        S[sp++] = JVal.I(70);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L5996:;
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOB); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_idx)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(24);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 6034;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L6776;
        L6040:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(24);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L6098; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOB); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_idx)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(24);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 6092;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L6776;
        L6098:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(29);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L6183; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(27);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L6139; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(4);
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_hp); }
        S[sp++] = JVal.I(4);
        S[sp++] = JVal.I(50);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L6139:;
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOB); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_idx)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(24);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 6177;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L6776;
        L6183:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(33);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L6241; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOB); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_idx)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(24);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 6235;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L6776;
        L6241:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(38);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L6300; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(6);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOB); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_idx)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(24);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 6294;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L6776;
        L6300:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(43);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L6359; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(7);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOB); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_idx)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(24);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 6353;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L6776;
        L6359:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(49);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L6466; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(5);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOB); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_idx)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(24);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 6411;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = JVal.I(0);
        V[3] = S[--sp];
        goto L6452;
        L6419:;
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgPilll); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[3];
        S[sp++] = JVal.I(20);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(20);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(135);
        S[sp++] = JVal.I(33);
        _tryPc = 6446;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        V[3].i += 1;
        L6452:;
        S[sp++] = V[3];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(42);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L6419; }
        goto L6776;
        L6466:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(55);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L6554; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(49);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L6491; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_hp); }
        S[sp++] = JVal.I(4);
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L6491:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        if (S[--sp].i != 0) goto L6776;
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOB); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_idx)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(24);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 6548;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L6776;
        L6554:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(61);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L6589; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(6);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(12);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(8);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        goto L6776;
        L6589:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(61);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L6617; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(-64);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        goto L6776;
        L6617:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(66);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L6639; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        goto L6776;
        L6639:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(103);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L6661; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(3);
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L6776;
        L6661:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(110);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L6695; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(121);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L6695; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = JVal.I(5);
        S[sp++] = JVal.I(29);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L6776;
        L6695:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(121);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L6712; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        goto L6776;
        L6712:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(152);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L6776; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(240);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(152);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(9);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        _tryPc = 6739;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(292);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(152);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(9);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(240);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(152);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        _tryPc = 6773;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        L6776:;
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOB); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_idx)); }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(2);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = JVal.I(2);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(34);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 6808;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOB); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_idx)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(3);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(79);
        S[sp++] = JVal.I(33);
        _tryPc = 6838;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgHero); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(93);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(24);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[2];
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 6881;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.mo_stop)); }
        if (S[--sp].i != 0) goto L6920;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i != 0) goto L6910;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(1);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L7293;
        L6910:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L7293;
        L6920:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.mo_stop)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L6967; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_x)); }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_x = _v; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgDD); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_x)); }
        S[sp++] = JVal.I(13);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(134);
        S[sp++] = JVal.I(33);
        _tryPc = 6956;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(4);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        goto L7293;
        L6967:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.mo_stop)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L7040; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_x)); }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_x = _v; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgDD); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_x)); }
        S[sp++] = JVal.I(13);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(134);
        S[sp++] = JVal.I(33);
        _tryPc = 7003;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i != 0) goto L7030;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(1);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L7293;
        L7030:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L7293;
        L7040:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.mo_stop)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L7067; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(6);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        goto L7293;
        L7067:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.mo_stop)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L7094; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(14);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        goto L7293;
        L7094:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.mo_stop)); }
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L7110; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(4);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        goto L7293;
        L7110:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.mo_stop)); }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L7203; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgRing); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(145);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(9);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 7156;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgRing); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(145);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 7197;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L7293;
        L7203:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.mo_stop)); }
        S[sp++] = JVal.I(7);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L7293; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgRing); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(145);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(38);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(9);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 7249;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgRing); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(145);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(38);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 7290;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L7293:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_idx)); }
        if (S[--sp].i != 0) goto L7308;
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_idx = _v; }
        goto L7313;
        L7308:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_idx = _v; }
        L7313:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(199);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L7412; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(67);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L7412; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(108);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L7412; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(201);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOB); }
        S[sp++] = JVal.I(6);
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = JVal.I(184);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = JVal.I(5);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(14);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 7370;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = JVal.I(5);
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(81);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L7401; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(95);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L7583; }
        L7401:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = JVal.I(5);
        S[sp++] = JVal.I(29);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L7583;
        L7412:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(107);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L7447; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(113);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L7447; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgE_box); }
        S[sp++] = JVal.I(123);
        S[sp++] = JVal.I(15);
        S[sp++] = JVal.I(20);
        _tryPc = 7441;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L7583;
        L7447:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(112);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L7483; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(118);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L7483; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgE_box); }
        S[sp++] = JVal.I(162);
        S[sp++] = JVal.I(15);
        S[sp++] = JVal.I(20);
        _tryPc = 7477;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L7583;
        L7483:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(117);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L7520; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(129);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L7520; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgE_box); }
        S[sp++] = JVal.I(162);
        S[sp++] = JVal.I(15);
        S[sp++] = JVal.I(20);
        _tryPc = 7514;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L7583;
        L7520:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(131);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L7583; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOB); }
        S[sp++] = JVal.I(6);
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = JVal.I(184);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = JVal.I(5);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(14);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(33);
        _tryPc = 7552;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = JVal.I(5);
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(146);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L7583; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_y); }
        S[sp++] = JVal.I(5);
        S[sp++] = JVal.I(29);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L7583:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(12);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L7831; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(55);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L7831; }
        S[sp++] = V[1];
        S[sp++] = JVal.I((int)(16776960));
        _tryPc = 7605;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(78);
        S[sp++] = JVal.I(25);
        S[sp++] = JVal.I(5);
        _tryPc = 7633;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.I((int)(14211584));
        _tryPc = 7640;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(81);
        S[sp++] = JVal.I(25);
        S[sp++] = JVal.I(2);
        _tryPc = 7668;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.I((int)(16711680));
        _tryPc = 7675;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(78);
        S[sp++] = JVal.I(25);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_hp); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_max_hp); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        S[sp++] = JVal.I(5);
        _tryPc = 7717;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.I((int)(13893632));
        _tryPc = 7724;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(81);
        S[sp++] = JVal.I(25);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_hp); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_max_hp); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        S[sp++] = JVal.I(2);
        _tryPc = 7766;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        _tryPc = 7771;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(4);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.move_gap_x)); }
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.START_X)); }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(78);
        S[sp++] = JVal.I(25);
        S[sp++] = JVal.I(5);
        _tryPc = 7799;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.drawRect(_a0, _a1, _a2, _a3); }
        goto L7831;
        L7805:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(15);
        _tryPc = 7808;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.O("load");
        S[sp++] = JVal.I(120);
        S[sp++] = JVal.I(146);
        S[sp++] = JVal.I(3);
        _tryPc = 7821;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(333);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        L7831:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        goto L8405;
        L7844:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(333);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L8166; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        if (S[--sp].i != 0) goto L8024;
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        _tryPc = 7863;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        _tryPc = 7869;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1000);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.stage = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.chap = _v; }
        S[sp++] = V[0];
        _tryPc = 7885;
        { var _recv = (GameScreen)S[--sp].o; _recv.make_map2(); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        _tryPc = 7891;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.load_img(_a0); }
        S[sp++] = V[0];
        _tryPc = 7895;
        { var _recv = (GameScreen)S[--sp].o; _recv.make_buf2(); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(200);
        _tryPc = 7902;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.load_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(8);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_y = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_idx = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(20);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(1);
        S[sp++] = JVal.I(25);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_x); }
        S[sp++] = JVal.I(2);
        S[sp++] = JVal.I(21);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_idx); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_mo_stop); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_et); }
        S[sp++] = JVal.I(1);
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_tt); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.e_tt); }
        S[sp++] = JVal.I(1);
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(200);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.game_on = _v; }
        goto L8405;
        L8024:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(200);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L8041; }
        S[sp++] = V[0];
        _tryPc = 8035;
        { var _recv = (GameScreen)S[--sp].o; _recv.init_game(); }
        goto L8405;
        L8041:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(199);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L8405; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(201);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L8133; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgBuf = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(9);
        _tryPc = 8069;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(10);
        _tryPc = 8075;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(11);
        _tryPc = 8081;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        _tryPc = 8087;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(13);
        _tryPc = 8093;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(100);
        _tryPc = 8099;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(20);
        _tryPc = 8105;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.menu_mode = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        _tryPc = 8115;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.load_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        _tryPc = 8120;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.load_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(202);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        goto L8405;
        L8133:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(202);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L8405; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.game_on = _v; }
        goto L8405;
        L8166:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        if (S[--sp].i != 0) goto L8301;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        if (S[--sp].i != 0) goto L8269;
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        _tryPc = 8182;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(240);
        S[sp++] = JVal.I(320);
        _tryPc = 8194;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.I((int)(16777215));
        _tryPc = 8201;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(160);
        S[sp++] = JVal.I(240);
        S[sp++] = JVal.I(161);
        _tryPc = 8215;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.O("/logoTxt0.png");
        _tryPc = 8222;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        S[sp++] = JVal.I(120);
        S[sp++] = JVal.I(80);
        S[sp++] = JVal.I(3);
        _tryPc = 8230;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.O("/logoTxt1.png");
        _tryPc = 8237;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        S[sp++] = JVal.I(120);
        S[sp++] = JVal.I(240);
        S[sp++] = JVal.I(3);
        _tryPc = 8246;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        goto L8256;
        L8252:;
        V[2] = S[--sp];
        goto L8256;
        L8256:;
        S[sp++] = V[0];
        S[sp++] = V[1];
        { var _v = ((JGraphics)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.gg = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.DF); }
        S[sp++] = JVal.I(1);
        { var _v = ((S[--sp]).i != 0); var _r = (DefaultMidlet)S[--sp].o; _r.start_app = _v; }
        L8269:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(14);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L8288; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        _tryPc = 8285;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.MPlay(_a0); }
        L8288:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        goto L8405;
        L8301:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(123);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L8405; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgLogo); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(20);
        _tryPc = 8319;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        _tryPc = 8324;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(293);
        S[sp++] = JVal.I(240);
        S[sp++] = JVal.I(30);
        _tryPc = 8337;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L8395; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgWel); }
        S[sp++] = JVal.I(120);
        S[sp++] = JVal.I(42);
        S[sp++] = JVal.I(3);
        _tryPc = 8359;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgPlay); }
        S[sp++] = JVal.I(5);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_y)); }
        S[sp++] = JVal.I(20);
        _tryPc = 8374;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOp); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_r_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_y)); }
        S[sp++] = JVal.I(24);
        _tryPc = 8392;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        L8395:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        L8405:;
        return;
        } catch (System.Exception _ex) {
            if (_tryPc >= 3169 && _tryPc < 3185) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 3188; continue; }
            if (_tryPc >= 5429 && _tryPc < 5453) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 5456; continue; }
            if (_tryPc >= 8218 && _tryPc < 8249) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 8252; continue; }
            throw;
        }
        }
    }

    public void run()
    {
        JVal[] S = new JVal[7];
        JVal[] V = new JVal[4];
        int sp = 0;
        V[0] = JVal.O(this);
        int _nextPc = 0;
        int _tryPc = 0;
        while (true) {
        try {
        switch (_nextPc) {
            case 0: goto L0;
            case 27: goto L27;
            case 1750: goto L1750;
            case 1870: goto L1870;
            case 1995: goto L1995;
            case 2035: goto L2035;
            case 2059: goto L2059;
        }
        L0:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((_r.game_on) ? 1 : 0); }
        if (S[--sp].i == 0) goto L2050;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1723; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.game_speed)); }
        S[sp - 1] = JVal.L((long)S[sp - 1].i);
        _tryPc = 21;
        { var _a0 = (S[--sp]).l; JThread.sleep(_a0); }
        goto L31;
        L27:;
        V[1] = S[--sp];
        goto L31;
        L31:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L133; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(22);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L56; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(3);
        _tryPc = 50;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.change_map(_a0); }
        goto L1588;
        L56:;
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(2);
        _tryPc = 66;
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.check_map(_a0, _a1, _a2))); }
        if (S[--sp].i >= 0) goto L102;
        S[sp++] = V[0];
        S[sp++] = JVal.I(-2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_idx = _v; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(7);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        goto L107;
        L102:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        L107:;
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(0);
        _tryPc = 117;
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.check_item(_a0, _a1, _a2); }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        goto L1588;
        L133:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L235; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L157; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        _tryPc = 151;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.change_map(_a0); }
        goto L1588;
        L157:;
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(2);
        _tryPc = 169;
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.check_map(_a0, _a1, _a2))); }
        if (S[--sp].i >= 0) goto L204;
        S[sp++] = V[0];
        S[sp++] = JVal.I(-1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_idx = _v; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(7);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        goto L209;
        L204:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        L209:;
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(0);
        _tryPc = 219;
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.check_item(_a0, _a1, _a2); }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        goto L1588;
        L235:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L540; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.sadari)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L260; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.auto_move)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1588; }
        L260:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(-56);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L508; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_y = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L297; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.auto_move = _v; }
        L297:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L452; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.stage = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(7);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_y = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        S[sp++] = JVal.I(7);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L415; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(9);
        _tryPc = 337;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(13);
        _tryPc = 343;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(100);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_y = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L385; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        _tryPc = 363;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(100);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.chap = _v; }
        goto L392;
        L385:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(200);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        L392:;
        S[sp++] = V[0];
        S[sp++] = JVal.O("load");
        S[sp++] = JVal.I(120);
        S[sp++] = JVal.I(146);
        S[sp++] = JVal.I(3);
        _tryPc = 402;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(444);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        goto L457;
        L415:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        _tryPc = 417;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.change_map(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.O("a");
        S[sp++] = JVal.I(0);
        _tryPc = 424;
        { var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.addStage(_a0, _a1); }
        S[sp++] = V[0];
        S[sp++] = JVal.O("b");
        S[sp++] = JVal.I(1);
        _tryPc = 431;
        { var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.addStage(_a0, _a1); }
        S[sp++] = V[0];
        S[sp++] = JVal.O("c");
        S[sp++] = JVal.I(2);
        _tryPc = 438;
        { var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.addStage(_a0, _a1); }
        S[sp++] = V[0];
        _tryPc = 442;
        { var _recv = (GameScreen)S[--sp].o; _recv.init_en(); }
        S[sp++] = V[0];
        _tryPc = 446;
        { var _recv = (GameScreen)S[--sp].o; _recv.init_ob(); }
        goto L457;
        L452:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        L457:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(100);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L1588; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(1);
        _tryPc = 478;
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.check_map(_a0, _a1, _a2))); }
        S[sp++] = JVal.I(52);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L495; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(10);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        goto L1588;
        L495:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.ing_ss = _v; }
        goto L1588;
        L508:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L521; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.auto_move = _v; }
        L521:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.ing_ss = _v; }
        goto L1588;
        L540:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L649; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.sadari)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1588; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(56);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L630; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_y = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = JVal.I(1);
        _tryPc = 598;
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.check_map(_a0, _a1, _a2))); }
        V[1] = S[--sp];
        S[sp++] = V[1];
        S[sp++] = JVal.I(52);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L617; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(10);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        goto L1588;
        L617:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.ing_ss = _v; }
        goto L1588;
        L630:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.ing_ss = _v; }
        goto L1588;
        L649:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(9);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L808; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(20);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L808; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(14);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L706; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(23);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L698; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        goto L741;
        L698:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(3);
        _tryPc = 700;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.change_map(_a0); }
        goto L741;
        L706:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(12);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L741; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L736; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        goto L741;
        L736:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        _tryPc = 738;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.change_map(_a0); }
        L741:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(-30);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L794; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(13);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L1588; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        goto L1588;
        L794:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        goto L1588;
        L808:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(19);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L1281; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(30);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L1281; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        if (S[--sp].i != 0) goto L1105;
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(2);
        _tryPc = 845;
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.check_map(_a0, _a1, _a2))); }
        if (S[--sp].i <= 0) goto L992;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tmp_move)); }
        if (S[--sp].i != 0) goto L940;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(13);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L886; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(7);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        goto L920;
        L886:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(13);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L909; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(11);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        goto L920;
        L909:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(14);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        L920:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        if (S[--sp].i >= 0) goto L932;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        L932:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        goto L1588;
        L940:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tmp_move)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L966; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(4);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        goto L1588;
        L966:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tmp_move)); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1588; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        goto L1588;
        L992:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(24);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1044; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(23);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L1020; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        L1020:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(-2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(14);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1091; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(7);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        goto L1091;
        L1044:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(22);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1091; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L1071; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        L1071:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(-1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(13);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1091; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(9);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        L1091:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(16);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        goto L1588;
        L1105:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(24);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1155; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(23);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L1147; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        goto L1190;
        L1147:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(3);
        _tryPc = 1149;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.change_map(_a0); }
        goto L1190;
        L1155:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(22);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1190; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L1185; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        goto L1190;
        L1185:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        _tryPc = 1187;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.change_map(_a0); }
        L1190:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(-10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1588; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(12);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L1588; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(14);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1249; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(1);
        _tryPc = 1229;
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.check_att(_a0, _a1, _a2))); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1588; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        goto L1588;
        L1249:;
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(-1);
        _tryPc = 1261;
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.check_att(_a0, _a1, _a2))); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1588; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        goto L1588;
        L1281:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        if (S[--sp].i >= 0) goto L1588;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(7);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L1553; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(32);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1437; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_y = _v; }
        S[sp++] = JVal.I(0);
        V[1] = S[--sp];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(9);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1342; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        V[1] = S[--sp];
        goto L1366;
        L1342:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(7);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1359; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        V[1] = S[--sp];
        goto L1366;
        L1359:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        V[1] = S[--sp];
        L1366:;
        S[sp++] = V[0];
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(2);
        _tryPc = 1373;
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.check_map(_a0, _a1, _a2))); }
        if (S[--sp].i <= 0) goto L1465;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(7);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L1465; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(7);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(-2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1416; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        goto L1429;
        L1416:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1429; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        L1429:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        goto L1465;
        L1437:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(-10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L1460; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(16);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        goto L1465;
        L1460:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        L1465:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1502; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L1494; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        goto L1538;
        L1494:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        _tryPc = 1496;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.change_map(_a0); }
        goto L1538;
        L1502:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(-2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1538; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(23);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L1533; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        goto L1538;
        L1533:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(3);
        _tryPc = 1535;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.change_map(_a0); }
        L1538:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.mo_stop)); }
        if (S[--sp].i != 0) goto L1588;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        goto L1588;
        L1553:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(100);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(-100);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.state = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(11);
        _tryPc = 1573;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        _tryPc = 1578;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.MPlay(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1000);
        _tryPc = 1585;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.call_vib(_a0); }
        L1588:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.sn_m); }
        S[sp++] = JVal.I(3);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i <= 0) goto L1682;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.sn_m); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1682; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.sn_m); }
        S[sp++] = JVal.I(2);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1682; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.sn_m); }
        S[sp++] = JVal.I(1);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L1682; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.sn_m); }
        S[sp++] = JVal.I(1);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L1682; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.tmp_move = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.game_on = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        _tryPc = 1673;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.load_sn(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(77);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        L1682:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.att_d)); }
        if (S[--sp].i == 0) goto L1712;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.att_d)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.att_d = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.att_d)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1712; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.att_d = _v; }
        L1712:;
        S[sp++] = V[0];
        _tryPc = 1713;
        { var _recv = (GameScreen)S[--sp].o; _recv.repaint(); }
        S[sp++] = V[0];
        _tryPc = 1717;
        { var _recv = (GameScreen)S[--sp].o; _recv.serviceRepaints(); }
        goto L0;
        L1723:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(20);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L1741; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(50);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1824; }
        L1741:;
        S[sp++] = JVal.L(6L);
        _tryPc = 1744;
        { var _a0 = (S[--sp]).l; JThread.sleep(_a0); }
        goto L1754;
        L1750:;
        V[1] = S[--sp];
        goto L1754;
        L1754:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(50);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1813; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.game_on = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(11);
        _tryPc = 1791;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(50);
        _tryPc = 1797;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.load_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(51);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("wel");
        { var _v = ((string)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.msg = _v; }
        L1813:;
        S[sp++] = V[0];
        _tryPc = 1814;
        { var _recv = (GameScreen)S[--sp].o; _recv.repaint(); }
        S[sp++] = V[0];
        _tryPc = 1818;
        { var _recv = (GameScreen)S[--sp].o; _recv.serviceRepaints(); }
        goto L0;
        L1824:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L1840; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1895; }
        L1840:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L0; }
        S[sp++] = JVal.I(20);
        V[1] = S[--sp];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1862; }
        S[sp++] = JVal.I(80);
        V[1] = S[--sp];
        L1862:;
        S[sp++] = V[1];
        S[sp - 1] = JVal.L((long)S[sp - 1].i);
        _tryPc = 1864;
        { var _a0 = (S[--sp]).l; JThread.sleep(_a0); }
        goto L1874;
        L1870:;
        V[2] = S[--sp];
        goto L1874;
        L1874:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        S[sp++] = V[0];
        _tryPc = 1885;
        { var _recv = (GameScreen)S[--sp].o; _recv.repaint(); }
        S[sp++] = V[0];
        _tryPc = 1889;
        { var _recv = (GameScreen)S[--sp].o; _recv.serviceRepaints(); }
        goto L0;
        L1895:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(200);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L1953; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(333);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L1953; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(110);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L1953; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(115);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L1953; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(311);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L1953; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(444);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2010; }
        L1953:;
        S[sp++] = JVal.I(20);
        V[1] = S[--sp];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(200);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L1984; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(110);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L1984; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(115);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1987; }
        L1984:;
        S[sp++] = JVal.I(55);
        V[1] = S[--sp];
        L1987:;
        S[sp++] = V[1];
        S[sp - 1] = JVal.L((long)S[sp - 1].i);
        _tryPc = 1989;
        { var _a0 = (S[--sp]).l; JThread.sleep(_a0); }
        goto L1999;
        L1995:;
        V[2] = S[--sp];
        goto L1999;
        L1999:;
        S[sp++] = V[0];
        _tryPc = 2000;
        { var _recv = (GameScreen)S[--sp].o; _recv.repaint(); }
        S[sp++] = V[0];
        _tryPc = 2004;
        { var _recv = (GameScreen)S[--sp].o; _recv.serviceRepaints(); }
        goto L0;
        L2010:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(123);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L2026; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        if (S[--sp].i != 0) goto L0;
        L2026:;
        S[sp++] = JVal.L(30L);
        _tryPc = 2029;
        { var _a0 = (S[--sp]).l; JThread.sleep(_a0); }
        goto L2039;
        L2035:;
        V[1] = S[--sp];
        goto L2039;
        L2039:;
        S[sp++] = V[0];
        _tryPc = 2040;
        { var _recv = (GameScreen)S[--sp].o; _recv.repaint(); }
        S[sp++] = V[0];
        _tryPc = 2044;
        { var _recv = (GameScreen)S[--sp].o; _recv.serviceRepaints(); }
        goto L0;
        L2050:;
        S[sp++] = JVal.L(100L);
        _tryPc = 2053;
        { var _a0 = (S[--sp]).l; JThread.sleep(_a0); }
        goto L0;
        L2059:;
        V[1] = S[--sp];
        goto L0;
        } catch (System.Exception _ex) {
            if (_tryPc >= 16 && _tryPc < 24) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 27; continue; }
            if (_tryPc >= 1741 && _tryPc < 1747) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 1750; continue; }
            if (_tryPc >= 1862 && _tryPc < 1867) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 1870; continue; }
            if (_tryPc >= 1987 && _tryPc < 1992) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 1995; continue; }
            if (_tryPc >= 2026 && _tryPc < 2032) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 2035; continue; }
            if (_tryPc >= 2050 && _tryPc < 2056) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 2059; continue; }
            throw;
        }
        }
    }

    public void change_map(int p0)
    {
        JVal[] S = new JVal[5];
        JVal[] V = new JVal[3];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.I((int)(p0));
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_dir = _v; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L40; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L39; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.stage = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(23);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        goto L73;
        L39:;
        return;
        L40:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L73; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        if (S[--sp].i == 0) goto L72;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.stage = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        goto L73;
        L72:;
        return;
        L73:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.game_on = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(8);
        S[sp++] = JVal.I(8);
        { var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.make_map(_a0, _a1); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(8);
        S[sp++] = JVal.I(8);
        { var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.make_buf(_a0, _a1); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.game_on = _v; }
        return;
    }

    public int check_map(int p0, int p1, int p2)
    {
        JVal[] S = new JVal[5];
        JVal[] V = new JVal[6];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.I((int)(p0));
        V[2] = JVal.I((int)(p1));
        V[3] = JVal.I((int)(p2));
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.map); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        V[4] = S[--sp];
        S[sp++] = V[3];
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L26; }
        S[sp++] = V[4];
        S[sp++] = JVal.I(52);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L26; }
        S[sp++] = JVal.I(-1);
        return (S[--sp]).i;
        L26:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.map); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (System.Array)S[--sp].o; S[sp++] = JVal.O(_a.GetValue(_i)); }
        S[sp++] = V[1];
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        { int _i = S[--sp].i; var _a = (sbyte[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        return (S[--sp]).i;
    }

    public void check_item(int p0, int p1, int p2)
    {
        JVal[] S = new JVal[7];
        JVal[] V = new JVal[7];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.I((int)(p0));
        V[2] = JVal.I((int)(p1));
        V[3] = JVal.I((int)(p2));
        S[sp++] = JVal.I(0);
        V[4] = S[--sp];
        goto L534;
        L6:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.o_k); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i == 0) goto L531;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.o_st); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L531; }
        S[sp++] = V[2];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.o_y); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L531; }
        S[sp++] = V[1];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.o_x); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L531; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.o_k); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L89; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.o_k); }
        S[sp++] = V[4];
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gold)); }
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.gold = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(5);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.MPlay(_a0); }
        goto L514;
        L89:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.o_k); }
        S[sp++] = V[4];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L514; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.o_k); }
        S[sp++] = V[4];
        S[sp++] = JVal.I(3);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(10);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.state = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.I((int)(10842880));
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(219);
        S[sp++] = JVal.I(240);
        S[sp++] = JVal.I(38);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgConCon); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(219);
        S[sp++] = JVal.I(20);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.I((int)(16777215));
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L248; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        if (S[--sp].i != 0) goto L248;
        S[sp++] = V[0];
        S[sp++] = JVal.O("item0");
        S[sp++] = JVal.I(155);
        S[sp++] = JVal.I(242);
        S[sp++] = JVal.I(6);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgGetItem); }
        S[sp++] = JVal.I(58);
        S[sp++] = JVal.I(237);
        S[sp++] = JVal.I(20);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_rng = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(10);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_dem = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(100);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.load_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(5);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.MPlay(_a0); }
        return;
        L248:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L337; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L337; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L337; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("item1");
        S[sp++] = JVal.I(155);
        S[sp++] = JVal.I(242);
        S[sp++] = JVal.I(6);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgGetItem); }
        S[sp++] = JVal.I(58);
        S[sp++] = JVal.I(237);
        S[sp++] = JVal.I(20);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_rng)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L331; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(3);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_rng = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(15);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_dem = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(100);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.load_img(_a0); }
        L331:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(5);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.MPlay(_a0); }
        return;
        L337:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.get_rnd(_a0))); }
        if (S[--sp].i != 0) goto L453;
        S[sp++] = V[0];
        S[sp++] = JVal.I(3);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.get_rnd(_a0))); }
        if (S[--sp].i != 0) goto L392;
        S[sp++] = V[0];
        S[sp++] = JVal.O("item4");
        S[sp++] = JVal.I(157);
        S[sp++] = JVal.I(242);
        S[sp++] = JVal.I(6);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.pt); }
        S[sp++] = JVal.I(1);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(9);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L428; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.pt); }
        S[sp++] = JVal.I(1);
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L428;
        L392:;
        S[sp++] = V[0];
        S[sp++] = JVal.O("item3");
        S[sp++] = JVal.I(157);
        S[sp++] = JVal.I(242);
        S[sp++] = JVal.I(6);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.pt); }
        S[sp++] = JVal.I(0);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(9);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L428; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.pt); }
        S[sp++] = JVal.I(0);
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L428:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgGetItem); }
        S[sp++] = JVal.I(58);
        S[sp++] = JVal.I(237);
        S[sp++] = JVal.I(20);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _recv = (GameScreen)S[--sp].o; _recv.draw_pt(); }
        goto L509;
        L453:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(5);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.get_rnd(_a0))); }
        S[sp++] = JVal.I(23);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        V[5] = S[--sp];
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gold)); }
        S[sp++] = V[5];
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.gold = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = V[5];
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O("   VÀNG");
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        S[sp++] = JVal.I(120);
        S[sp++] = JVal.I(231);
        S[sp++] = JVal.I(17);
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawString(_a0, _a1, _a2, _a3); }
        L509:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(5);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.MPlay(_a0); }
        L514:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gold)); }
        S[sp++] = JVal.I(999);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L531; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(999);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.gold = _v; }
        L531:;
        V[4].i += 1;
        L534:;
        S[sp++] = V[4];
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L6; }
        return;
    }

    public int get_rnd(int p0)
    {
        JVal[] S = new JVal[4];
        JVal[] V = new JVal[4];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.I((int)(p0));
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.rnd); }
        { var _recv = (JRandom)S[--sp].o; S[sp++] = JVal.I((int)(_recv.nextInt())); }
        S[sp++] = V[1];
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        V[2] = S[--sp];
        S[sp++] = V[2];
        return (S[--sp]).i;
    }

    public int get_rnd2(int p0)
    {
        JVal[] S = new JVal[4];
        JVal[] V = new JVal[4];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.I((int)(p0));
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.rnd); }
        { var _recv = (JRandom)S[--sp].o; S[sp++] = JVal.I((int)(_recv.nextInt())); }
        S[sp++] = V[1];
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        V[2] = S[--sp];
        S[sp++] = V[2];
        if (S[--sp].i >= 0) goto L17;
        S[sp++] = V[2];
        S[sp - 1].i = -S[sp - 1].i;
        V[2] = S[--sp];
        L17:;
        S[sp++] = V[2];
        return (S[--sp]).i;
    }

    public void goto_menu()
    {
        JVal[] S = new JVal[4];
        JVal[] V = new JVal[2];
        int sp = 0;
        V[0] = JVal.O(this);
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgBuf = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(9);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(10);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(11);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(13);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(100);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(20);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.menu_mode = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.load_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.load_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.tmp_move = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.auto_move = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.key_pp = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.sadari = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_idx = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dem = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.game_on = _v; }
        return;
    }

    public override void keyReleased(int p0)
    {
        JVal[] S = new JVal[4];
        JVal[] V = new JVal[3];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.I((int)(p0));
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L45; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L25; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L30; }
        L25:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        L30:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.key_pp = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.sadari = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.tmp_move = _v; }
        L45:;
        return;
    }

    public override void keyPressed(int p0)
    {
        JVal[] S = new JVal[7];
        JVal[] V = new JVal[5];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.I((int)(p0));
        int _nextPc = 0;
        int _tryPc = 0;
        while (true) {
        try {
        switch (_nextPc) {
            case 0: goto L0;
            case 1651: goto L1651;
            case 1948: goto L1948;
            case 2249: goto L2249;
        }
        L0:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2199; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.auto_move)); }
        if (S[--sp].i != 0) goto L2199;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.state)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2076; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dem)); }
        S[sp++] = JVal.I(99);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L2076; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.p_mode)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2076; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L52; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(50);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L535; }
        L52:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L69; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L535; }
        L69:;
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(1);
        _tryPc = 81;
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.check_map(_a0, _a1, _a2))); }
        V[2] = S[--sp];
        S[sp++] = V[2];
        S[sp++] = JVal.I(56);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L110; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        if (S[--sp].i == 0) goto L132;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L132; }
        L110:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(56);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L238; }
        S[sp++] = V[2];
        S[sp++] = JVal.I(59);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L238; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L238; }
        L132:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.tmp_mo = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_idx = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(-12);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[2];
        S[sp++] = JVal.I(56);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L186; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        goto L206;
        L186:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L206; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_x = _v; }
        L206:;
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(1);
        _tryPc = 220;
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.check_map(_a0, _a1, _a2))); }
        S[sp++] = JVal.I(58);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2189; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("shop");
        { var _v = ((string)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.msg = _v; }
        goto L2189;
        L238:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(52);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L287; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        if (S[--sp].i == 0) goto L287;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L287; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(6);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(10);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.sadari = _v; }
        goto L2189;
        L287:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L331; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_idx = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        goto L2189;
        L331:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2189; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(6);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(10);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.sadari = _v; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_y = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        if (S[--sp].i != 0) goto L409;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_y = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((_r.ing_ss) ? 1 : 0); }
        if (S[--sp].i != 0) goto L2189;
        S[sp++] = V[0];
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v1 = S[sp - 1]; var _v2 = S[sp - 2]; S[sp - 2] = _v1; S[sp - 1] = _v2; S[sp++] = _v1; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        goto L2189;
        L409:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L427; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(-56);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        goto L2189;
        L427:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(16);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L445; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(-48);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        goto L2189;
        L445:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(24);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L463; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(-40);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        goto L2189;
        L463:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(32);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L481; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(-32);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        goto L2189;
        L481:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(40);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L499; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(-24);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        goto L2189;
        L499:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(48);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L517; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(-16);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        goto L2189;
        L517:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(56);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2189; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(-8);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        goto L2189;
        L535:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(49);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L574; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L574; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_idx = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(8);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(12);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        goto L2189;
        L574:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(51);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L613; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L613; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_idx = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(6);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(14);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        goto L2189;
        L613:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(-2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L625; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(56);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1023; }
        L625:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L991; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(30);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L991; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L991; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(20);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L991; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(8);
        _tryPc = 671;
        { var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_recv.check_map(_a0, _a1, _a2))); }
        S[sp++] = JVal.I(52);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L734; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i %= _b; }
        if (S[--sp].i == 0) goto L734;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L734; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L734; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L2189; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(8);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(10);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.sadari = _v; }
        goto L2189;
        L734:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(12);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L769; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.tmp_mo)); }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((string)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.msg = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        goto L2189;
        L769:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L975; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.auto_move)); }
        if (S[--sp].i != 0) goto L975;
        S[sp++] = V[0];
        S[sp++] = JVal.I(8);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(10);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.sadari = _v; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_y = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        if (S[--sp].i != 0) goto L849;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_y = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((_r.ing_ss) ? 1 : 0); }
        if (S[--sp].i != 0) goto L2189;
        S[sp++] = V[0];
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v1 = S[sp - 1]; var _v2 = S[sp - 2]; S[sp - 2] = _v1; S[sp - 1] = _v2; S[sp++] = _v1; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        goto L2189;
        L849:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(-8);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L867; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(56);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        goto L2189;
        L867:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(-16);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L885; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(48);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        goto L2189;
        L885:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(-24);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L903; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(40);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        goto L2189;
        L903:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(-32);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L921; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(32);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        goto L2189;
        L921:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(-40);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L939; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(24);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        goto L2189;
        L939:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(-48);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L957; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(16);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        goto L2189;
        L957:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp++] = JVal.I(-56);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2189; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(8);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        goto L2189;
        L975:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L2189; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        goto L2189;
        L991:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(30);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L2189; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(8);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        S[sp - 1].i = -S[sp - 1].i;
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.y_gap = _v; }
        goto L2189;
        L1023:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((_r.key_pp) ? 1 : 0); }
        if (S[--sp].i != 0) goto L1108;
        S[sp++] = V[1];
        S[sp++] = JVal.I(-3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L1042; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(52);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1108; }
        L1042:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L1064; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        goto L2189;
        L1064:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L1100; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(9);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L1100; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L1100; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(7);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2189; }
        L1100:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(-1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.tmp_move = _v; }
        goto L2189;
        L1108:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((_r.key_pp) ? 1 : 0); }
        if (S[--sp].i != 0) goto L1193;
        S[sp++] = V[1];
        S[sp++] = JVal.I(-4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L1127; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(54);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1193; }
        L1127:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L1149; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(4);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        goto L2189;
        L1149:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L1185; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(7);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L1185; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L1185; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(9);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2189; }
        L1185:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.tmp_move = _v; }
        goto L2189;
        L1193:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(-5);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L1205; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(53);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1482; }
        L1205:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L1482; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L1482; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.att_d)); }
        if (S[--sp].i == 0) goto L1231;
        return;
        L1231:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L1449; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.god)); }
        if (S[--sp].i == 0) goto L1256;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.god)); }
        S[sp++] = JVal.I(200);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L1449; }
        L1256:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_idx = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L1376; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_dir)); }
        if (S[--sp].i != 0) goto L1376;
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_x)); }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_x = _v; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_y)); }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_y = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L1312; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        L1312:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_rng)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L1325; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.att_d = _v; }
        L1325:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        if (S[--sp].i != 0) goto L1350;
        S[sp++] = V[0];
        S[sp++] = JVal.I(4);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_dir = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        _tryPc = 1344;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.MPlay(_a0); }
        goto L1449;
        L1350:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1449; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(5);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(-1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_dir = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        _tryPc = 1370;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.MPlay(_a0); }
        goto L1449;
        L1376:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_dir)); }
        if (S[--sp].i != 0) goto L1449;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L1401; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(9);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1415; }
        L1401:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(13);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        _tryPc = 1409;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.MPlay(_a0); }
        goto L1444;
        L1415:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L1433; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(7);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1444; }
        L1433:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(14);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_mo = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        _tryPc = 1441;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.MPlay(_a0); }
        L1444:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mo_stop = _v; }
        L1449:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(12);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2189; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.msg); }
        S[sp++] = JVal.O("shop");
        { var _b = S[--sp].o; var _a = S[--sp].o; if (!ReferenceEquals(_a, _b)) goto L2189; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((string)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.msg = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(50);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        goto L2189;
        L1482:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.special)); }
        if (S[--sp].i != 0) goto L1696;
        S[sp++] = V[1];
        S[sp++] = JVal.I(48);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1696; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.y_gap)); }
        if (S[--sp].i != 0) goto L1696;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L1696; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(8);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L1696; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(12);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L1696; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.mp)); }
        S[sp++] = JVal.I(33);
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.special = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.special)); }
        if (S[--sp].i <= 0) goto L2189;
        S[sp++] = V[0];
        S[sp++] = JVal.I(-10);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_y2 = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(-6);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_y1 = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_idx = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.special)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L1623; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 1582;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/fff");
        _tryPc = 1588;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.special)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        _tryPc = 1597;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 1602;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 1605;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 1608;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgFF = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(100);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.god = _v; }
        goto L1648;
        L1623:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.special)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1648; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/fff1.png");
        _tryPc = 1635;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgFF = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(200);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.god = _v; }
        L1648:;
        goto L1655;
        L1651:;
        V[2] = S[--sp];
        goto L1655;
        L1655:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.mp)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.special)); }
        S[sp++] = JVal.I(33);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mp = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.mp)); }
        if (S[--sp].i >= 0) goto L1683;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mp = _v; }
        L1683:;
        S[sp++] = V[0];
        _tryPc = 1684;
        { var _recv = (GameScreen)S[--sp].o; _recv.draw_stat(); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(6);
        _tryPc = 1690;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.MPlay(_a0); }
        goto L2189;
        L1696:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(-7);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1743; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(400);
        _tryPc = 1706;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.load_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.game_on = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(-1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(100);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.p_mode = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(100);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        S[sp++] = V[0];
        _tryPc = 1737;
        { var _recv = (GameScreen)S[--sp].o; _recv.repaint(); }
        goto L2189;
        L1743:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(-6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1821; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.game_on = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(20);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.state = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.I(0);
        _tryPc = 1765;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(293);
        S[sp++] = JVal.I(240);
        S[sp++] = JVal.I(30);
        _tryPc = 1781;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        S[sp++] = JVal.O("m_resume");
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_r_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_y)); }
        S[sp++] = JVal.I(24);
        _tryPc = 1798;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        S[sp++] = JVal.O("pause");
        S[sp++] = JVal.I(120);
        S[sp++] = JVal.I(200);
        S[sp++] = JVal.I(3);
        _tryPc = 1811;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.draw_img(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        _tryPc = 1815;
        { var _recv = (GameScreen)S[--sp].o; _recv.repaint(); }
        goto L2189;
        L1821:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(55);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L1833; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(57);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2189; }
        L1833:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L1859; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L1859; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_mo)); }
        S[sp++] = JVal.I(12);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2189; }
        L1859:;
        S[sp++] = JVal.I(0);
        V[2] = S[--sp];
        S[sp++] = V[1];
        S[sp++] = JVal.I(55);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1884; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_hp)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_max_hp)); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1879; }
        return;
        L1879:;
        S[sp++] = JVal.I(0);
        V[2] = S[--sp];
        goto L1904;
        L1884:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(57);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1904; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.mp)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.max_mp)); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L1902; }
        return;
        L1902:;
        S[sp++] = JVal.I(1);
        V[2] = S[--sp];
        L1904:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.pt); }
        S[sp++] = V[2];
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        if (S[--sp].i <= 0) goto L2189;
        S[sp++] = V[0];
        S[sp++] = JVal.O(new JStringBuffer());
        S[sp] = S[sp - 1]; sp++;
        _tryPc = 1918;
        { var _recv = (JStringBuffer)S[--sp].o; _recv._init(); }
        S[sp++] = JVal.O("/fff");
        _tryPc = 1924;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = V[2];
        _tryPc = 1928;
        { var _a0 = (S[--sp]).i; var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        S[sp++] = JVal.O(".png");
        _tryPc = 1933;
        { var _a0 = ((string)(S[--sp]).o); var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.append(_a0)); }
        _tryPc = 1936;
        { var _recv = (JStringBuffer)S[--sp].o; S[sp++] = JVal.O(_recv.toString()); }
        _tryPc = 1939;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgFF = _v; }
        goto L1952;
        L1948:;
        V[3] = S[--sp];
        goto L1952;
        L1952:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.special = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(107);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.god = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(-10);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_y2 = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(-6);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_y1 = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.pt); }
        S[sp++] = V[2];
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[2];
        if (S[--sp].i != 0) goto L2026;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_hp)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_max_hp)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_hp = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_hp)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_max_hp)); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L2060; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_max_hp)); }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_hp = _v; }
        goto L2060;
        L2026:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.mp)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.max_mp)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i /= _b; }
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mp = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.mp)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.max_mp)); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L2060; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.max_mp)); }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.mp = _v; }
        L2060:;
        S[sp++] = V[0];
        _tryPc = 2061;
        { var _recv = (GameScreen)S[--sp].o; _recv.draw_pt(); }
        S[sp++] = V[0];
        _tryPc = 2065;
        { var _recv = (GameScreen)S[--sp].o; _recv.draw_stat(); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(5);
        _tryPc = 2070;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.MPlay(_a0); }
        goto L2189;
        L2076:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.state)); }
        S[sp++] = JVal.I(20);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2162; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(-7);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2189; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.state = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(293);
        S[sp++] = JVal.I(240);
        S[sp++] = JVal.I(30);
        _tryPc = 2109;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgPause); }
        S[sp++] = JVal.I(5);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_y)); }
        S[sp++] = JVal.I(20);
        _tryPc = 2127;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOp); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_r_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_y)); }
        S[sp++] = JVal.I(24);
        _tryPc = 2148;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.game_on = _v; }
        _tryPc = 2156;
        {  JRuntimeHelpers.Gc(); }
        goto L2189;
        L2162:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.state)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2189; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L2189; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.state = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.game_on = _v; }
        L2189:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.state)); }
        S[sp++] = JVal.I(-100);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4622; }
        return;
        L2199:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2744; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L4622; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(-6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2279; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.menu_mode)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2261; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgLL = _v; }
        _tryPc = 2234;
        {  JRuntimeHelpers.Gc(); }
        S[sp++] = V[0];
        S[sp++] = JVal.O("/mm.png");
        _tryPc = 2240;
        { var _a0 = ((string)(S[--sp]).o); S[sp++] = JVal.O(JImage.createImage(_a0)); }
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgLL = _v; }
        goto L2253;
        L2249:;
        V[2] = S[--sp];
        goto L2253;
        L2253:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.menu_mode = _v; }
        goto L2279;
        L2261:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(311);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.game_on = _v; }
        return;
        L2279:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2333; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L2323; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.menu_mode)); }
        if (S[--sp].i != 0) goto L2307;
        S[sp++] = V[0];
        S[sp++] = JVal.I(4);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        goto L2333;
        L2307:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.menu_mode)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2333; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        goto L2333;
        L2323:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        L2333:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(-2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2404; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.menu_mode)); }
        if (S[--sp].i != 0) goto L2375;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L2362; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        goto L2404;
        L2362:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        goto L2404;
        L2375:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.menu_mode)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2404; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2399; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        goto L2404;
        L2399:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        L2404:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.menu_mode)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2537; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(-5);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L2436; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(-7);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L2436; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(48);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L2737; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(51);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L2737; }
        L2436:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(48);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L2450; }
        S[sp++] = V[0];
        S[sp++] = V[1];
        S[sp++] = JVal.I(49);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        L2450:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        if (S[--sp].i != 0) goto L2470;
        S[sp++] = V[0];
        S[sp++] = JVal.I(311);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.game_on = _v; }
        return;
        L2470:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2737; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("a");
        S[sp++] = JVal.I(0);
        _tryPc = 2482;
        { var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.printStage(_a0, _a1); }
        S[sp++] = V[0];
        S[sp++] = JVal.O("b");
        S[sp++] = JVal.I(1);
        _tryPc = 2489;
        { var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.printStage(_a0, _a1); }
        S[sp++] = V[0];
        S[sp++] = JVal.O("c");
        S[sp++] = JVal.I(2);
        _tryPc = 2496;
        { var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.printStage(_a0, _a1); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        _tryPc = 2501;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2524; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        if (S[--sp].i != 0) goto L2524;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        L2524:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(311);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.game_on = _v; }
        return;
        L2537:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.menu_mode)); }
        if (S[--sp].i != 0) goto L2737;
        S[sp++] = V[1];
        S[sp++] = JVal.I(-5);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L2568; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(-7);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L2568; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(48);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L2737; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(54);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L2737; }
        L2568:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(48);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L2582; }
        S[sp++] = V[0];
        S[sp++] = V[1];
        S[sp++] = JVal.I(49);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        L2582:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        if (S[--sp].i != 0) goto L2602;
        S[sp++] = V[0];
        S[sp++] = JVal.I(311);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.game_on = _v; }
        return;
        L2602:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2664; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("a");
        S[sp++] = JVal.I(0);
        _tryPc = 2614;
        { var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.printStage(_a0, _a1); }
        S[sp++] = V[0];
        S[sp++] = JVal.O("b");
        S[sp++] = JVal.I(1);
        _tryPc = 2621;
        { var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.printStage(_a0, _a1); }
        S[sp++] = V[0];
        S[sp++] = JVal.O("c");
        S[sp++] = JVal.I(2);
        _tryPc = 2628;
        { var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.printStage(_a0, _a1); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.stage)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2651; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.chap)); }
        if (S[--sp].i != 0) goto L2651;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        L2651:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(311);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.game_on = _v; }
        return;
        L2664:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2688; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.DF); }
        S[sp++] = JVal.I(1);
        _tryPc = 2677;
        { var _a0 = ((S[--sp]).i != 0); var _recv = (DefaultMidlet)S[--sp].o; _recv.destroyApp(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.DF); }
        _tryPc = 2684;
        { var _recv = (DefaultMidlet)S[--sp].o; _recv.notifyDestroyed(); }
        return;
        L2688:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L2737; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L2737; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(-1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.p_mode = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.b_step = _v; }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp - 1].i = -S[sp - 1].i;
        _tryPc = 2725;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.load_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp - 1].i = -S[sp - 1].i;
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        L2737:;
        S[sp++] = V[0];
        _tryPc = 2738;
        { var _recv = (GameScreen)S[--sp].o; _recv.repaint(); }
        goto L4622;
        L2744:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(51);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3457; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L2764; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(50);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2789; }
        L2764:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        if (S[--sp].i != 0) goto L2779;
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        goto L2789;
        L2779:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        L2789:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(-2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L2801; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(56);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2827; }
        L2801:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2817; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        goto L2827;
        L2817:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        L2827:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(-3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L2839; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(52);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2864; }
        L2839:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        if (S[--sp].i != 0) goto L2854;
        S[sp++] = V[0];
        S[sp++] = JVal.I(4);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        goto L2864;
        L2854:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        L2864:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(-4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L2876; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(54);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2902; }
        L2876:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2892; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        goto L2902;
        L2892:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        L2902:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(-5);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L2920; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(-7);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L2920; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(53);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3450; }
        L2920:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3002; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        if (S[--sp].i != 0) goto L2942;
        S[sp++] = V[0];
        S[sp++] = JVal.O("p3r2");
        { var _v = ((string)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.msg = _v; }
        L2942:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2957; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("p5r3");
        { var _v = ((string)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.msg = _v; }
        L2957:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2972; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("p7r4");
        { var _v = ((string)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.msg = _v; }
        L2972:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L2987; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("Máu");
        { var _v = ((string)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.msg = _v; }
        L2987:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3002; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("Mana");
        { var _v = ((string)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.msg = _v; }
        L3002:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        if (S[--sp].i != 0) goto L3356;
        S[sp++] = JVal.I(0);
        V[2] = S[--sp];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gold)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.item_p); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a < _b) goto L3349; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L3124; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.pt); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(9);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L3094; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.pt); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp] = S[sp - 2]; S[sp + 1] = S[sp - 1]; sp += 2;
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3084; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("ppp");
        { var _v = ((string)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.msg = _v; }
        goto L3323;
        L3084:;
        S[sp++] = V[0];
        S[sp++] = JVal.O("ppp");
        { var _v = ((string)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.msg = _v; }
        goto L3323;
        L3094:;
        S[sp++] = JVal.I(-1);
        V[2] = S[--sp];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3114; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("hfull");
        { var _v = ((string)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.msg = _v; }
        goto L3323;
        L3114:;
        S[sp++] = V[0];
        S[sp++] = JVal.O("mfull");
        { var _v = ((string)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.msg = _v; }
        goto L3323;
        L3124:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        if (S[--sp].i != 0) goto L3183;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_rng)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L3154; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("ppp");
        { var _v = ((string)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.msg = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_rng = _v; }
        goto L3183;
        L3154:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_rng)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3174; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("aaaa");
        { var _v = ((string)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.msg = _v; }
        S[sp++] = JVal.I(-1);
        V[2] = S[--sp];
        goto L3183;
        L3174:;
        S[sp++] = V[0];
        S[sp++] = JVal.O("bbbb");
        { var _v = ((string)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.msg = _v; }
        S[sp++] = JVal.I(-1);
        V[2] = S[--sp];
        L3183:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3243; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_rng)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L3214; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("ppp");
        { var _v = ((string)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.msg = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(3);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_rng = _v; }
        goto L3243;
        L3214:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_rng)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3234; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("aaaa");
        { var _v = ((string)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.msg = _v; }
        S[sp++] = JVal.I(-1);
        V[2] = S[--sp];
        goto L3243;
        L3234:;
        S[sp++] = V[0];
        S[sp++] = JVal.O("bbbb");
        { var _v = ((string)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.msg = _v; }
        S[sp++] = JVal.I(-1);
        V[2] = S[--sp];
        L3243:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3303; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_rng)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L3274; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("ppp");
        { var _v = ((string)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.msg = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(4);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_rng = _v; }
        goto L3303;
        L3274:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_rng)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3294; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("aaaa");
        { var _v = ((string)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.msg = _v; }
        S[sp++] = JVal.I(-1);
        V[2] = S[--sp];
        goto L3303;
        L3294:;
        S[sp++] = V[0];
        S[sp++] = JVal.O("bbbb");
        { var _v = ((string)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.msg = _v; }
        S[sp++] = JVal.I(-1);
        V[2] = S[--sp];
        L3303:;
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.w_rng)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; S[sp - 1].i *= _b; }
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.w_dem = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(100);
        _tryPc = 3320;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.load_img(_a0); }
        L3323:;
        S[sp++] = V[2];
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L3356; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.gold)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.item_p); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.gold = _v; }
        goto L3356;
        L3349:;
        S[sp++] = V[0];
        S[sp++] = JVal.O("not");
        { var _v = ((string)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.msg = _v; }
        L3356:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3450; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(50);
        _tryPc = 3367;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(11);
        _tryPc = 3373;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.load_img(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.I(0);
        _tryPc = 3381;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(150);
        S[sp++] = JVal.I(128);
        S[sp++] = JVal.I(11);
        _tryPc = 3397;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOp); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_r_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_y)); }
        S[sp++] = JVal.I(24);
        _tryPc = 3418;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgPause); }
        S[sp++] = JVal.I(5);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_y)); }
        S[sp++] = JVal.I(20);
        _tryPc = 3436;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(10);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.game_on = _v; }
        L3450:;
        S[sp++] = V[0];
        _tryPc = 3451;
        { var _recv = (GameScreen)S[--sp].o; _recv.repaint(); }
        goto L4622;
        L3457:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(100);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3733; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3497; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3487; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(5);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        goto L3497;
        L3487:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        L3497:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(-2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3529; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3519; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        goto L3529;
        L3519:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        L3529:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3564; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(-3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3553; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.vol = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(5);
        _tryPc = 3550;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.MPlay(_a0); }
        L3553:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(-4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3564; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.vol = _v; }
        L3564:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(-7);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L3588; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(-5);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L3588; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(48);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L3706; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(54);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L3706; }
        L3588:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(48);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L3602; }
        S[sp++] = V[0];
        S[sp++] = V[1];
        S[sp++] = JVal.I(48);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        L3602:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3622; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(400);
        _tryPc = 3614;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        _tryPc = 3618;
        { var _recv = (GameScreen)S[--sp].o; _recv.goto_menu(); }
        return;
        L3622:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3646; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.DF); }
        S[sp++] = JVal.I(1);
        _tryPc = 3635;
        { var _a0 = ((S[--sp]).i != 0); var _recv = (DefaultMidlet)S[--sp].o; _recv.destroyApp(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.DF); }
        _tryPc = 3642;
        { var _recv = (DefaultMidlet)S[--sp].o; _recv.notifyDestroyed(); }
        return;
        L3646:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3675; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(400);
        _tryPc = 3658;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(10);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.game_on = _v; }
        _tryPc = 3672;
        {  JRuntimeHelpers.Gc(); }
        L3675:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3706; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(400);
        _tryPc = 3687;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(-1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.b_step = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(-2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        L3706:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(-8);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3726; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(10);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.game_on = _v; }
        _tryPc = 3723;
        {  JRuntimeHelpers.Gc(); }
        L3726:;
        S[sp++] = V[0];
        _tryPc = 3727;
        { var _recv = (GameScreen)S[--sp].o; _recv.repaint(); }
        goto L4622;
        L3733:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(77);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4084; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(-5);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L3754; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(53);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3918; }
        L3754:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a >= _b) goto L3784; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.m_mode)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        S[sp++] = V[0];
        _tryPc = 3778;
        { var _recv = (GameScreen)S[--sp].o; _recv.repaint(); }
        goto L4622;
        L3784:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.I(0);
        _tryPc = 3789;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(293);
        S[sp++] = JVal.I(240);
        S[sp++] = JVal.I(30);
        _tryPc = 3805;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOp); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_r_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_y)); }
        S[sp++] = JVal.I(24);
        _tryPc = 3826;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgPause); }
        S[sp++] = JVal.I(5);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_y)); }
        S[sp++] = JVal.I(20);
        _tryPc = 3844;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.sn_m); }
        S[sp++] = JVal.I(3);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L3889; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.sn_m); }
        S[sp++] = JVal.I(3);
        S[sp++] = JVal.I(2);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.sn_m); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(2);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.sn_m); }
        S[sp++] = JVal.I(1);
        S[sp++] = JVal.I(7);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.sn_m); }
        S[sp++] = JVal.I(2);
        S[sp++] = JVal.I(3);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L3896;
        L3889:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.sn_m); }
        S[sp++] = JVal.I(3);
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L3896:;
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((string[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.strSN = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(10);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.game_on = _v; }
        _tryPc = 3912;
        {  JRuntimeHelpers.Gc(); }
        goto L4622;
        L3918:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(-7);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4622; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.I(0);
        _tryPc = 3929;
        { var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.setColor(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(293);
        S[sp++] = JVal.I(240);
        S[sp++] = JVal.I(30);
        _tryPc = 3945;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JGraphics)S[--sp].o; _recv.fillRect(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgOp); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_r_x)); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_y)); }
        S[sp++] = JVal.I(24);
        _tryPc = 3966;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.gg); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.imgPause); }
        S[sp++] = JVal.I(5);
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.btn_y)); }
        S[sp++] = JVal.I(20);
        _tryPc = 3984;
        { var _a3 = (S[--sp]).i; var _a2 = (S[--sp]).i; var _a1 = (S[--sp]).i; var _a0 = ((JImage)(S[--sp]).o); var _recv = (JGraphics)S[--sp].o; _recv.drawImage(_a0, _a1, _a2, _a3); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.sn_m); }
        S[sp++] = JVal.I(3);
        { int _i = S[--sp].i; var _a = (int[])S[--sp].o; S[sp++] = JVal.I(_a[_i]); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4029; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.sn_m); }
        S[sp++] = JVal.I(3);
        S[sp++] = JVal.I(2);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.sn_m); }
        S[sp++] = JVal.I(0);
        S[sp++] = JVal.I(2);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.sn_m); }
        S[sp++] = JVal.I(1);
        S[sp++] = JVal.I(7);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.sn_m); }
        S[sp++] = JVal.I(2);
        S[sp++] = JVal.I(3);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        goto L4036;
        L4029:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.sn_m); }
        S[sp++] = JVal.I(3);
        S[sp++] = JVal.I(0);
        { int _v = S[--sp].i; int _i = S[--sp].i; var _a = (int[])S[--sp].o; _a[_i] = _v; }
        L4036:;
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((string[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.strSN = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(10);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.game_on = _v; }
        _tryPc = 4052;
        {  JRuntimeHelpers.Gc(); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L4071; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_dir)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4076; }
        L4071:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_dir = _v; }
        L4076:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.key_pp = _v; }
        goto L4622;
        L4084:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        if (S[--sp].i >= 0) goto L4439;
        S[sp++] = V[1];
        S[sp++] = JVal.I(-5);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L4103; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(-7);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4159; }
        L4103:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(-100);
        _tryPc = 4106;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.del_img(_a0); }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(-3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4125; }
        S[sp++] = V[0];
        S[sp++] = JVal.O("d");
        S[sp++] = JVal.I(3);
        _tryPc = 4122;
        { var _a1 = (S[--sp]).i; var _a0 = ((string)(S[--sp]).o); var _recv = (GameScreen)S[--sp].o; _recv.addStage(_a0, _a1); }
        L4125:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.p_mode)); }
        S[sp++] = JVal.I(100);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L4147; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(5);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        goto L4153;
        L4147:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(10);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        L4153:;
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.game_on = _v; }
        return;
        L4159:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(-3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4360; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(-1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4201; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.p_mode)); }
        if (S[--sp].i != 0) goto L4188;
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.p_mode = _v; }
        goto L4233;
        L4188:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.p_mode)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.p_mode = _v; }
        goto L4233;
        L4201:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(-2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4233; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.p_mode)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4223; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.p_mode = _v; }
        goto L4233;
        L4223:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.p_mode)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.p_mode = _v; }
        L4233:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.p_mode)); }
        if (S[--sp].i != 0) goto L4267;
        S[sp++] = V[1];
        S[sp++] = JVal.I(-3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4256; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.vol = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(5);
        _tryPc = 4253;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.MPlay(_a0); }
        L4256:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(-4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4267; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.vol = _v; }
        L4267:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.p_mode)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4304; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(-3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4293; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.vib = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1000);
        _tryPc = 4290;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.call_vib(_a0); }
        L4293:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(-4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4304; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.vib = _v; }
        L4304:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.p_mode)); }
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4360; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(-3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4336; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_speed)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L4336; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_speed)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_speed = _v; }
        L4336:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(-4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4360; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_speed)); }
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L4360; }
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.h_speed)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.h_speed = _v; }
        L4360:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(-2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4432; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(-3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4400; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.b_step)); }
        if (S[--sp].i != 0) goto L4390;
        S[sp++] = V[0];
        S[sp++] = JVal.I(4);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.b_step = _v; }
        goto L4400;
        L4390:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.b_step)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i -= _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.b_step = _v; }
        L4400:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(-4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4432; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.b_step)); }
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4422; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.b_step = _v; }
        goto L4432;
        L4422:;
        S[sp++] = V[0];
        S[sp] = S[sp - 1]; sp++;
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.b_step)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; S[sp - 1].i += _b; }
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.b_step = _v; }
        L4432:;
        S[sp++] = V[0];
        _tryPc = 4433;
        { var _recv = (GameScreen)S[--sp].o; _recv.repaint(); }
        goto L4622;
        L4439:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        if (S[--sp].i != 0) goto L4471;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        if (S[--sp].i <= 0) goto L4622;
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        _tryPc = 4455;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.load_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        _tryPc = 4465;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.MPlay(_a0); }
        goto L4622;
        L4471:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(200);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4496; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(-7);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4622; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(117);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        goto L4622;
        L4496:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4545; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(7);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L4622; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage[])(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgE = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgAw = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgPT = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(123);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.ani_step = _v; }
        _tryPc = 4539;
        {  JRuntimeHelpers.Gc(); }
        goto L4622;
        L4545:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(123);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4622; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.ani_step)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a <= _b) goto L4622; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(-6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a == _b) goto L4574; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(-7);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4622; }
        L4574:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(-7);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4588; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.menu_mode = _v; }
        goto L4599;
        L4588:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(-6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L4599; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(1);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.menu_mode = _v; }
        L4599:;
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JImage)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.imgWel = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        _tryPc = 4606;
        { var _a0 = (S[--sp]).i; var _recv = (GameScreen)S[--sp].o; _recv.load_img(_a0); }
        S[sp++] = V[0];
        S[sp++] = JVal.I(2);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.screen = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.m_mode = _v; }
        _tryPc = 4619;
        {  JRuntimeHelpers.Gc(); }
        L4622:;
        return;
        } catch (System.Exception _ex) {
            if (_tryPc >= 1569 && _tryPc < 1648) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 1651; continue; }
            if (_tryPc >= 1913 && _tryPc < 1945) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 1948; continue; }
            if (_tryPc >= 2237 && _tryPc < 2246) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 2249; continue; }
            throw;
        }
        }
    }

    public void MPlay(int p0)
    {
        JVal[] S = new JVal[7];
        JVal[] V = new JVal[5];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.I((int)(p0));
        int _nextPc = 0;
        int _tryPc = 0;
        while (true) {
        try {
        switch (_nextPc) {
            case 0: goto L0;
            case 129: goto L129;
        }
        L0:;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.vol)); }
        if (S[--sp].i <= 0) goto L133;
        S[sp++] = V[0];
        S[sp++] = JVal.O(null);
        { var _v = ((JAudioClip)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.audioClip = _v; }
        S[sp++] = JVal.O(null);
        V[2] = S[--sp];
        S[sp++] = V[1];
        if (S[--sp].i != 0) goto L25;
        S[sp++] = JVal.O("/0.mid");
        V[2] = S[--sp];
        goto L95;
        L25:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L37; }
        S[sp++] = JVal.O("/1.mid");
        V[2] = S[--sp];
        goto L95;
        L37:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(2);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L49; }
        S[sp++] = JVal.O("/3.mid");
        V[2] = S[--sp];
        goto L95;
        L49:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(3);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L61; }
        S[sp++] = JVal.O("/4.mid");
        V[2] = S[--sp];
        goto L95;
        L61:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(4);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L73; }
        S[sp++] = JVal.O("/5.mid");
        V[2] = S[--sp];
        goto L95;
        L73:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(5);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L85; }
        S[sp++] = JVal.O("/6.mid");
        V[2] = S[--sp];
        goto L95;
        L85:;
        S[sp++] = V[1];
        S[sp++] = JVal.I(6);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L95; }
        S[sp++] = JVal.O("/7.mid");
        V[2] = S[--sp];
        L95:;
        S[sp++] = JVal.O(null);
        S[sp] = S[sp - 1]; sp++;
        S[sp++] = V[2];
        _tryPc = 100;
        { var _a0 = (string)S[--sp].o; sp--; S[sp - 1] = JVal.O(_a0); }
        V[3] = S[--sp];
        S[sp++] = V[0];
        S[sp++] = JVal.O(new JAudioClip());
        S[sp] = S[sp - 1]; sp++;
        S[sp++] = JVal.I(3);
        S[sp++] = V[3];
        _tryPc = 111;
        { var _a1 = ((string)(S[--sp]).o); var _a0 = (S[--sp]).i; var _recv = (JAudioClip)S[--sp].o; _recv._init(_a0, _a1); }
        { var _v = ((JAudioClip)(S[--sp]).o); var _r = (GameScreen)S[--sp].o; _r.audioClip = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.audioClip); }
        S[sp++] = JVal.I(1);
        S[sp++] = JVal.I(3);
        _tryPc = 123;
        { var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; var _recv = (JAudioClip)S[--sp].o; _recv.play(_a0, _a1); }
        goto L133;
        L129:;
        V[3] = S[--sp];
        goto L133;
        L133:;
        return;
        } catch (System.Exception _ex) {
            if (_tryPc >= 14 && _tryPc < 126) { sp = 0; S[sp++] = JVal.O(_ex); _nextPc = 129; continue; }
            throw;
        }
        }
    }

    public void call_vib(int p0)
    {
        JVal[] S = new JVal[4];
        JVal[] V = new JVal[3];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.I((int)(p0));
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.vib)); }
        S[sp++] = JVal.I(1);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L13; }
        S[sp++] = V[1];
        S[sp++] = JVal.I(3);
        { var _a1 = (S[--sp]).i; var _a0 = (S[--sp]).i; JVibration.start(_a0, _a1); }
        L13:;
        return;
    }

    public void showshow(int p0)
    {
        JVal[] S = new JVal[4];
        JVal[] V = new JVal[3];
        int sp = 0;
        V[0] = JVal.O(this);
        V[1] = JVal.I((int)(p0));
        S[sp++] = V[1];
        if (S[--sp].i != 0) goto L30;
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((_r.t_game_on) ? 1 : 0); }
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.game_on = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L57; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(100);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.p_mode = _v; }
        goto L57;
        L30:;
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((_r.game_on) ? 1 : 0); }
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.t_game_on = _v; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(0);
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.game_on = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.audioClip); }
        if (S[--sp].o == null) goto L57;
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.O(_r.audioClip); }
        { var _recv = (JAudioClip)S[--sp].o; _recv.stop(); }
        L57:;
        return;
    }

    public override void showNotify()
    {
        JVal[] S = new JVal[4];
        JVal[] V = new JVal[2];
        int sp = 0;
        V[0] = JVal.O(this);
        S[sp++] = V[0];
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((_r.t_game_on) ? 1 : 0); }
        { var _v = ((S[--sp]).i != 0); var _r = (GameScreen)S[--sp].o; _r.game_on = _v; }
        S[sp++] = V[0];
        { var _r = (GameScreen)S[--sp].o; S[sp++] = JVal.I((int)(_r.screen)); }
        S[sp++] = JVal.I(10);
        { int _b = S[--sp].i; int _a = S[--sp].i; if (_a != _b) goto L23; }
        S[sp++] = V[0];
        S[sp++] = JVal.I(100);
        { var _v = (S[--sp]).i; var _r = (GameScreen)S[--sp].o; _r.p_mode = _v; }
        L23:;
        return;
    }

}