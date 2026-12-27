using System;
using System.Collections.Generic;

namespace SuzerainStoryGuide.Core;

internal static class RiziaRouteRules
{
    internal const string RouteTitle = "里齐亚 · 和平联姻大一统 + 集权大帝 + 泛梅尔科帕联盟线";

    internal static readonly Dictionary<string, GuideVerdict> CuratedChoices = new Dictionary<string, GuideVerdict>(StringComparer.Ordinal)
    {
        // === Prologue ===
        ["0x0100005200000A6D"] = GuideVerdict.Good("与帕贝尔交好，增进宫廷和睦"),
        ["0x0100005200000B6D"] = GuideVerdict.Good("深情父王，利好家庭线"),
        ["0x0100005200000BB8"] = GuideVerdict.Rec("协助重建，+1预算开局"),
        ["0x0100005200000BA3"] = GuideVerdict.Good("惩治叛徒，+1权威开局"),
        ["0x0100005200000DD1"] = GuideVerdict.Rec("接受与阿克塞尔会面，铺垫联姻"),
        ["0x0100005200000DEC"] = GuideVerdict.Rec("对帕雷释放善意，和平联姻关键"),
        ["0x0100005200000DF3"] = GuideVerdict.Rec("认同两国破冰，和平联姻关键"),
        ["0x0100005200000DE5"] = GuideVerdict.Danger("对帕雷强硬敌意会阻碍和平联姻"),
        ["0x010000520003F57B"] = GuideVerdict.Danger("背叛阿克塞尔将严重破坏联姻信任！"),
        ["0x010000520000104C"] = GuideVerdict.Rec("拜访齐勒故居，提升对韦伦谈判力"),
        ["0x010000520000105A"] = GuideVerdict.Good("与雨果打猎，稳固托拉斯家族关系"),
        ["0x01000052000010DE"] = GuideVerdict.Rec("参军历练，+权威与军方威望"),
        ["0x01000052000010D0"] = GuideVerdict.Good("留任委员会，+2民意"),
        ["0x010000650000DC13"] = GuideVerdict.Rec("强化内政安全，+权威修正与稳定"),
        ["0x010000650000DC25"] = GuideVerdict.Good("王室公关，+5民意+1权威"),
        ["0x010000BD00001462"] = GuideVerdict.Good("轻松读小说首选"),

        // === Turn 1 Coronation & Family ===
        ["0x010000570000556E"] = GuideVerdict.Rec("宣告强大王权，契合集权大帝线"),
        ["0x010000570000555D"] = GuideVerdict.Rec("宣告和平重归完整，契合大一统"),
        ["0x0100005700005567"] = GuideVerdict.Good("睦邻外交，利好泛梅尔科帕联盟"),
        ["0x01000052000028FE"] = GuideVerdict.Danger("偏离集权大帝路线（转向民主立宪）"),
        ["0x0100005700005D9C"] = GuideVerdict.Rec("让维娜入阁！拉满父女好感，利好和平联姻"),
        ["0x0100005700005DAC"] = GuideVerdict.Rec("让维娜入阁！拉满父女好感，利好和平联姻"),

        // === Turn 2 Diplomacy, Zille, Vina ===
        ["0x0100005200021788"] = GuideVerdict.Rec("双边资助ATA协会！和平收复齐勒+帕雷神技"),
        ["0x0100005200021772"] = GuideVerdict.Good("资助齐勒ATA，和平夺回齐勒"),
        ["0x01000052000062A9"] = GuideVerdict.Rec("签索德兰酒水贸易，双篇联动大赚"),
        ["0x0100005200006614"] = GuideVerdict.Rec("签索德兰酒水贸易，双篇联动大赚"),
        ["0x0100005200007DB0"] = GuideVerdict.Danger("发表敌对演说将严重破坏齐勒和平谈判！"),
        ["0x0100005200007E1C"] = GuideVerdict.Danger("发表敌对演说将严重破坏齐勒和平谈判！"),
        ["0x010000520000645A"] = GuideVerdict.Rec("承诺维娜继位，父女同心"),
        ["0x0100005200021A88"] = GuideVerdict.Danger("废除君主制，彻底偏离集权大帝线"),
        ["0x0100005200021ACB"] = GuideVerdict.Warn("君主立宪意向，偏离集权大帝线"),

        // === Turn 3 Security, Visits ===
        ["0x0100005200008B0D"] = GuideVerdict.Rec("让忠诚的提图斯查父王毒杀案（保护帕贝尔）"),
        ["0x0100005200008B1B"] = GuideVerdict.Good("让忠诚的提图斯彻查父王毒杀案"),
        ["0x01000052000171BC"] = GuideVerdict.Good("收养布鲁诺小狗，维娜很开心"),
        ["0x0100005200015A54"] = GuideVerdict.Danger("偏离集权大帝线，勿与马努斯谈瓦解君主制"),

        // === Turn 4 Pales Gas Field (PEACEFUL BUY!) ===
        ["0x0100005200029B52"] = GuideVerdict.Danger("严禁封锁钻井船！会直接引爆帕雷战争"),
        ["0x0100005200029B6A"] = GuideVerdict.Danger("严禁封锁钻井船！会直接引爆帕雷战争"),
        ["0x0100005200027FD9"] = GuideVerdict.Danger("严禁封锁气田！和平联姻线绝不动武"),
        ["0x010000520002848B"] = GuideVerdict.Danger("严禁封锁气田！和平联姻线绝不动武"),
        ["0x0100005200027EA0"] = GuideVerdict.Rec("买断奥雷乌斯气田！和平联姻+能源暴涨关键"),
        ["0x0100005200027F72"] = GuideVerdict.Rec("买断奥雷乌斯气田！有预算兜底放心签"),
        ["0x01000074000130BC"] = GuideVerdict.Rec("买断奥雷乌斯气田！有预算兜底放心签"),
        ["0x01000074000130C3"] = GuideVerdict.Rec("买断奥雷乌斯气田！和平联姻关键"),
        ["0x01000074000130DA"] = GuideVerdict.Rec("买断奥雷乌斯气田！和平联姻关键"),
        ["0x01000074000130E2"] = GuideVerdict.Rec("买断奥雷乌斯气田！最划算买断价"),
        ["0x0100005200028BC7"] = GuideVerdict.Danger("白白放弃气田太亏，直接买断最赚"),
        ["0x0100005200029F5C"] = GuideVerdict.Warn("勿把气田和MITZ卖给莱斯皮亚"),

        // === Turn 5 MITZ, Morella, Vina to Pales, Wehlen ===
        ["0x010000520002294F"] = GuideVerdict.Rec("重谈MITZ协议：兼顾莫雷拉关系并踢走莱斯皮亚"),
        ["0x0100005200022948"] = GuideVerdict.Good("支持国有化也可拉拢莫雷拉"),
        ["0x0100005200025692"] = GuideVerdict.Rec("与黑格尔联手把莱斯皮亚踢出MITZ"),
        ["0x01000052000275D0"] = GuideVerdict.Rec("与莫雷拉50/50平分，踢走莱斯皮亚最爽！"),
        ["0x01000052000275D7"] = GuideVerdict.Good("踢走莱斯皮亚并给莫雷拉75%，极好关系"),
        ["0x010000520002B085"] = GuideVerdict.Rec("同意斡旋德迪亚边境，顺路铺垫泛梅尔科帕"),
        ["0x010000520002B13E"] = GuideVerdict.Rec("同意斡旋德迪亚边境，顺路铺垫泛梅尔科帕"),
        ["0x010000520002B093"] = GuideVerdict.Rec("给莫雷拉修能源管道，拉满盟友关系"),
        ["0x010000520002B14B"] = GuideVerdict.Rec("给莫雷拉修能源管道，拉满盟友关系"),
        ["0x010000520002CDB5"] = GuideVerdict.Rec("派维娜任驻帕雷特使，促成自然相爱联姻"),
        ["0x010000520002CDFE"] = GuideVerdict.Rec("派维娜任驻帕雷特使，促成和平联姻"),
        ["0x010000520002CE08"] = GuideVerdict.Rec("派维娜任驻帕雷特使，促成和平联姻"),
        ["0x010000520002D4AC"] = GuideVerdict.Danger("粗暴威胁会让维娜反感出逃"),
        ["0x010000520002D61B"] = GuideVerdict.Danger("粗暴威胁会让维娜反感出逃"),
        ["0x010000520002D42B"] = GuideVerdict.Warn("同意嫁马努斯会错失与帕雷王室联姻"),
        ["0x0100005200047AF1"] = GuideVerdict.Warn("选举改革会削弱王权，偏离集权大帝线"),
        ["0x01000052000578EB"] = GuideVerdict.Rec("查明韦伦齐勒爆炸案真相，揭露莱斯皮亚"),
        ["0x010000980000EE19"] = GuideVerdict.Rec("查明韦伦齐勒爆炸案真相，保护帕雷和平"),
        ["0x010000980000DFF5"] = GuideVerdict.Rec("继续查萨尔！他才是父王遇刺真凶"),
        ["0x010000980000E003"] = GuideVerdict.Rec("继续查萨尔！他才是父王遇刺真凶"),

        // === Turn 6 Pales Signing & Incident (KEEP PEACE!) ===
        ["0x0100009E00000375"] = GuideVerdict.Rec("正式签署奥雷乌斯气田买断协议，+8能源！"),
        ["0x01000051000457C7"] = GuideVerdict.Danger("部署海军将触发帕雷战争！"),
        ["0x01000051000457CE"] = GuideVerdict.Danger("部署海军将触发帕雷战争！"),
        ["0x0100005100045847"] = GuideVerdict.Danger("部署海军将触发帕雷战争！"),
        ["0x0100005100048A8E"] = GuideVerdict.Danger("宣战将彻底破坏和平联姻线！"),
        ["0x010000740000964D"] = GuideVerdict.Rec("启动联合调查，粉碎假旗阴谋保和平"),
        ["0x01000074000093BE"] = GuideVerdict.Rec("和平化解事件并确保维娜安全归来"),
        ["0x01000074000093CB"] = GuideVerdict.Rec("和平化解事件并确保维娜安全归来"),
        ["0x0100009800016E06"] = GuideVerdict.Warn("神权路线会偏离集权大帝路线"),
        ["0x010000980002D67E"] = GuideVerdict.Danger("神权国将覆盖集权大帝结局！"),

        // === Turn 7 Duke Visit, Marriage, Derdia, Iza ===
        ["0x010000740000CD71"] = GuideVerdict.Rec("联姻大捷！维娜保留托拉斯姓氏，帕雷归心"),
        ["0x010000520005B87D"] = GuideVerdict.Warn("尽量争取让维娜保留托拉斯姓氏"),
        ["0x010000740000D13C"] = GuideVerdict.Rec("缔结里齐亚-帕雷军事同盟！"),
        ["0x010000520004579E"] = GuideVerdict.Rec("维娜心甘情愿嫁阿克塞尔！和平大一统关键"),
        ["0x01000052000457A5"] = GuideVerdict.Rec("维娜嫁帕雷大公！和平大一统关键"),
        ["0x01000052000457EB"] = GuideVerdict.Rec("维娜同意嫁阿克塞尔！和平大一统关键"),
        ["0x010000520004987C"] = GuideVerdict.Rec("赠予亡妻戒指，感人家庭高光"),
        ["0x0100005200045253"] = GuideVerdict.Danger("逼嫁里科会导致维娜出逃！"),
        ["0x01000052000452ED"] = GuideVerdict.Danger("逼嫁里科会导致维娜出逃！"),
        ["0x0100005200045730"] = GuideVerdict.Warn("嫁马努斯将无法和平合并帕雷"),
        ["0x0100005200045797"] = GuideVerdict.Warn("嫁马努斯将无法和平合并帕雷"),
        ["0x010000520002F068"] = GuideVerdict.Rec("派提图斯参加慷慨决斗，大获德迪亚尊重"),
        ["0x010000520002F572"] = GuideVerdict.Rec("推进莫雷拉-德迪亚斡旋，拉入泛梅尔科帕"),
        ["0x0100005200030E3F"] = GuideVerdict.Rec("签德迪亚能源协议，+3预算并拉近盟友"),
        ["0x0100005200033D02"] = GuideVerdict.Danger("暗杀马努斯会引爆萨宗政变！"),
        ["0x0100005200033D62"] = GuideVerdict.Danger("暗杀马努斯会引爆萨宗政变！"),

        // === Turn 8 HOD Abolish (ABSOLUTISM!), Rusty Arrest, Zille, Wedding ===
        ["0x0100005200066F8B"] = GuideVerdict.Rec("正式解散代表院！确立绝对君主集权大帝"),
        ["0x0100005200067004"] = GuideVerdict.Rec("正式解散代表院！确立绝对君主集权大帝"),
        ["0x0100009E00006B36"] = GuideVerdict.Danger("推进宪政改革将偏离集权大帝线！"),
        ["0x01000052000654E4"] = GuideVerdict.Rec("逮捕叛国间谍拉斯蒂，皇家黄金收归国有！"),
        ["0x01000052000654EB"] = GuideVerdict.Rec("逮捕叛国间谍拉斯蒂，皇家黄金收归国有！"),
        ["0x01000052000654F2"] = GuideVerdict.Rec("逮捕叛国间谍拉斯蒂，皇家黄金收归国有！"),
        ["0x0100009E0000A9FB"] = GuideVerdict.Rec("共享莱斯皮亚黑料，和平压服斯莫拉克归还齐勒"),
        ["0x010000520004EC02"] = GuideVerdict.Rec("公布莱斯皮亚黑幕，掌握收复齐勒主动权"),
        ["0x010000980002AA62"] = GuideVerdict.Rec("公布莱斯皮亚黑幕，收复齐勒！"),
        ["0x010000520006568C"] = GuideVerdict.Rec("硬刚莱斯皮亚，公开其幕后罪行！"),
        ["0x010000980002EC68"] = GuideVerdict.Rec("同意齐勒公投（有ATA高支持度稳赢回归）"),
        ["0x010000980002ECD3"] = GuideVerdict.Rec("同意齐勒公投（有ATA高支持度稳赢回归）"),
        ["0x010000980002ECF5"] = GuideVerdict.Rec("同意齐勒公投（有ATA高支持度稳赢回归）"),
        ["0x010000520007D115"] = GuideVerdict.Rec("加码资助ATA，稳赢齐勒民心"),
        ["0x0100005200071879"] = GuideVerdict.Rec("依法逮捕毒杀父王的真凶萨尔"),
        ["0x0100009A0000D6FB"] = GuideVerdict.Rec("依法逮捕毒杀父王的真凶萨尔"),

        // === Turn 9 Zille Return, Intermerkopum Roundtable, Mediation ===
        ["0x0100005200053CCE"] = GuideVerdict.Rec("集权大帝推荐：齐勒归入帝国中央直辖！"),
        ["0x0100005200053CD5"] = GuideVerdict.Rec("集权大帝推荐：齐勒归入帝国中央直辖！"),
        ["0x0100005200053CDD"] = GuideVerdict.Rec("集权大帝推荐：齐勒归入帝国中央直辖！"),
        ["0x0100005200053CE5"] = GuideVerdict.Rec("集权大帝推荐：齐勒归入帝国中央直辖！"),
        ["0x0100005200053D24"] = GuideVerdict.Rec("集权大帝推荐：齐勒归入帝国中央直辖！"),
        ["0x0100005200053D34"] = GuideVerdict.Rec("集权大帝推荐：齐勒归入帝国中央直辖！"),
        ["0x010000520004CD8C"] = GuideVerdict.Rec("废除亵渎法，打通德迪亚与莫雷拉关系"),
        ["0x010000520004CD94"] = GuideVerdict.Rec("废除亵渎法，促成莫雷拉-德迪亚和解"),
        ["0x010000520004FEE5"] = GuideVerdict.Rec("建战略能源储备库！一举拉拢全员组建泛梅尔科帕"),
        ["0x010000520004FEBE"] = GuideVerdict.Rec("投入财政储备！促成泛梅尔科帕全员加盟"),
        ["0x0100005200050520"] = GuideVerdict.Rec("提供投资，锁死莫雷拉加盟"),
        ["0x010000520005050B"] = GuideVerdict.Rec("提供投资，锁死莫雷拉加盟"),
        ["0x01000052000506F0"] = GuideVerdict.Rec("提供防御装备，锁死帕雷加盟"),
        ["0x01000052000506E8"] = GuideVerdict.Rec("提供防御装备，锁死帕雷加盟"),
        ["0x0100006A0001B293"] = GuideVerdict.Danger("神权国路线，偏离集权大帝线！"),
        ["0x010000BE00000927"] = GuideVerdict.Rec("和平稳住三大家族，无需血洗寿宴"),

        // === Turn 10 HOD Shutdown, Unity, Succession ===
        ["0x010000980004972D"] = GuideVerdict.Rec("旧代表院改建国防总部，强化大帝威望"),
        ["0x0100005200068947"] = GuideVerdict.Rec("改建国防总部，增强帝国军力投射"),
        ["0x01000052000689B3"] = GuideVerdict.Rec("改建国防总部，增强帝国军力投射"),
        ["0x010000980004973E"] = GuideVerdict.Good("改建精英寄宿学校，+民意"),
        ["0x010000980003B7B1"] = GuideVerdict.Danger("严禁逮捕忠诚的提图斯！会失去黄金卫队保护"),
        ["0x010000520005441F"] = GuideVerdict.Danger("雨果叔叔并非真凶，勿冤枉自家托拉斯支柱"),
        ["0x0100005200054426"] = GuideVerdict.Danger("雨果叔叔并非真凶，勿冤枉自家托拉斯支柱"),
        ["0x01000052000534B5"] = GuideVerdict.Rec("确立长子/长女平等继承，让维娜合法继位大一统"),
        ["0x0100005200053569"] = GuideVerdict.Rec("维娜继承托拉斯王位，兼并帕雷名正言顺"),
        ["0x01000052000535A5"] = GuideVerdict.Rec("立维娜为继承人，圆满延续黄金时代"),
    };

    internal static readonly Dictionary<string, (bool sign, string reason)> CuratedBills = new Dictionary<string, (bool, string)>(StringComparer.Ordinal)
    {
        ["Turn10_RRGNationalization"] = (true, "皇家黄金国有化，增强王室财源与国威"),
        ["Turn10_Bill_RemoveDeathPenalty"] = (true, "开明人权法案，提升黄金时代民意"),
        ["Turn10_ReverseRRGNationalization"] = (false, "会削弱王室黄金收益，推荐否决"),
    };

    internal static readonly Dictionary<string, GuideVerdict> CuratedPanels = new Dictionary<string, GuideVerdict>(StringComparer.Ordinal)
    {
        // Prologue & Turn 1 Focus Panel
        ["Option_FocusPanel_Government_Absolutism"] = GuideVerdict.Rec("集权大帝线必选：强化绝对君主权！"),
        ["Option_FocusPanel_Government_Reform"] = GuideVerdict.Danger("立宪改革会偏离集权大帝线！"),
        ["Option_FocusPanel_Government_StatusQuo"] = GuideVerdict.Warn("维持现状，不如选绝对君主契合大帝线"),
        ["Option_FocusPanel_Economy_Diversification"] = GuideVerdict.Rec("经济多元化：开创黄金时代必选！"),
        ["Option_FocusPanel_Economy_Energy"] = GuideVerdict.Good("能源路线备选，多元化更利黄金时代"),
        ["Option_FocusPanel_Economy_Mixed"] = GuideVerdict.Good("混合经济稳健备选"),
        ["Option_FocusPanel_Diplomacy_ThirdWay"] = GuideVerdict.Rec("第三条道路：拉近帕雷与莫雷拉，铺垫泛梅尔科帕！"),
        ["Option_FocusPanel_Diplomacy_Appeasement"] = GuideVerdict.Good("绥靖缓和备选（利好齐勒外交）"),
        ["Option_FocusPanel_Diplomacy_Interventionism"] = GuideVerdict.Warn("强硬干涉易激化邻国矛盾"),
        ["Option_FocusPanel_MilitaryBranch_None"] = GuideVerdict.Rec("和平联姻不打帕雷战争，选不扩军最省预算"),
        ["Option_FocusPanel_MilitaryBranch_Army"] = GuideVerdict.Good("扩陆军增国威（和平线非必需）"),
        ["Option_FocusPanel_MilitaryBranch_Navy"] = GuideVerdict.Good("扩海军增投射（和平线非必需）"),
        ["Option_FocusPanel_MilitaryBranch_Airforce"] = GuideVerdict.Good("扩空军增威慑（和平线非必需）"),
        ["Concession_EnergyAgreement"] = GuideVerdict.Rec("签能源协议，拉满莫雷拉关系"),
        ["Concession_DerdiaAssistance"] = GuideVerdict.Rec("斡旋德迪亚边境，顺路铺垫泛梅尔科帕"),
        ["Concession_PollutionReparationsCheaper"] = GuideVerdict.Good("环保补偿，大加莫雷拉好感"),
        ["Concession_PollutionReparationsExpensive"] = GuideVerdict.Good("高额环保补偿，大加莫雷拉好感"),
        ["Demand_WehlenDiplomaticSupport"] = GuideVerdict.Rec("争取莫雷拉外交支持齐勒和平回归"),
        ["Demand_PalesANSupport"] = GuideVerdict.Good("争取莫雷拉国联外交支持"),
        ["CounterTerrorism_BanBluds"] = GuideVerdict.Danger("禁布尔德人会激怒戈尔孔达派，破坏德迪亚结盟！"),
        ["Option_ArrestedPeople_Manus"] = GuideVerdict.Danger("处决马努斯将引爆萨宗家族政变！"),
        ["Option_PalesRelations_Peaceful"] = GuideVerdict.Rec("对帕雷友好破冰，和平联姻起点"),
        ["Option_PalesRelations_Hostile"] = GuideVerdict.Danger("对帕雷敌意会阻碍和平联姻"),
        ["Option_SummersInRizia_Zille"] = GuideVerdict.Rec("齐勒故居，提升对韦伦谈判力"),
        ["Option_CrownPrinceFocus_InternalSecurity"] = GuideVerdict.Rec("强化安全，+权威修正与稳定"),
        ["Option_CrownPrinceFocus_PublicOpinion"] = GuideVerdict.Good("王室公关，高民意开局"),
        ["Option_Education_Military"] = GuideVerdict.Rec("从军历练，+权威+阿扎罗好感"),

        // Turn 3-8 Key Decisions
        ["Turn03_Decision_ZilleBombApology#0"] = GuideVerdict.Rec("体面致歉，稳住韦伦和平谈判"),
        ["Turn03_Decision_ZilleBombDenounceSO#0"] = GuideVerdict.Rec("谴责极端组织，加对韦伦谈判力"),
        ["Turn04_Decision_SordlandOffersInvestment#0"] = GuideVerdict.Rec("买索德兰国债！呼应本体经济大复苏血赚+12预算"),
        ["Turn04_Decision_WehlenIntelligence_Cooperate#0"] = GuideVerdict.Rec("合作调查齐勒案，拉升韦伦谈判力"),
        ["Turn05_Decision_GasomInvestOffer#0"] = GuideVerdict.Good("投资加松，呼应本体并增能源外交"),
        ["Turn05_Decision_DerdiaANSupport#0"] = GuideVerdict.Rec("国联支持德迪亚，铺垫泛梅尔科帕联盟"),
        ["Turn05_Decision_ZilleResistanceFunding#0"] = GuideVerdict.Rec("加码资助ATA！和平赢下齐勒公投"),
        ["Turn05_Decision_ZilleResistanceFunding#1"] = GuideVerdict.Rec("启动ATA资助！和平赢下齐勒"),
        ["Turn05_Decision_ZilleResistanceFunding#2"] = GuideVerdict.Warn("武装抵抗会恶化齐勒和平谈判"),
        ["Turn05_Decision_ZilleResistanceFunding#3"] = GuideVerdict.Warn("武装抵抗会恶化齐勒和平谈判"),
        ["Turn07_Decision_DerdiaVisit#0"] = GuideVerdict.Rec("接待德迪亚使团，拉拢盟友"),
        ["Turn07_Decision_SecondZilleResistanceFunding#0"] = GuideVerdict.Rec("继续加码ATA，稳拿齐勒公投胜利"),
        ["Turn07_Decision_SecondZilleResistanceFunding#1"] = GuideVerdict.Rec("资助ATA，和平收回齐勒"),
        ["Turn07_Decision_AntiAureusProtest#0"] = GuideVerdict.Rec("加强环保与补偿，和平安抚民意"),
        ["Turn07_Decision_NewSecurityCouncilor#1"] = GuideVerdict.Rec("提拔忠诚的提图斯执掌安全，防政变最稳！"),
        ["Turn08_Decision_HODMilitaryIntervention#0"] = GuideVerdict.Rec("派兵震慑代表院，顺利推进集权大帝线"),
        ["Turn08_Decision_IntermerkopumFounding#0"] = GuideVerdict.Rec("重金筹建泛梅尔科帕联盟，确保全员加盟！"),
        ["Turn08_Decision_MediateDerdiaMorella#0"] = GuideVerdict.Rec("全力斡旋德迪亚-莫雷拉，拉满双边好感！"),
        ["Turn08_Decision_MediateDerdiaWehlen#0"] = GuideVerdict.Rec("全力斡旋德迪亚-韦伦，确保联盟圆满！"),
        ["Turn09_Decision_PolioPandemic#0"] = GuideVerdict.Rec("全面启动医疗抗疫，保护臣民"),
        ["Turn09_Decision_HousingPetition#0"] = GuideVerdict.Rec("出资回购安置，展现开明大帝风范"),
    };

    // Rizia Royal Decrees (Core Absolutism + Golden Age Economy & Welfare + Traps!)
    internal static readonly Dictionary<string, GuideVerdict> CuratedDecrees = new Dictionary<string, GuideVerdict>(StringComparer.Ordinal)
    {
        // Core Centralization & Absolutism (防政变 + 集权大帝!)
        ["Order_ExpandGovernmentCapacityOne"] = GuideVerdict.Rec("集权核心：扩大王室行政权力（一）"),
        ["Order_ExpandGovernmentCapacityTwo"] = GuideVerdict.Rec("集权核心：扩大王室行政权力（二）"),
        ["Order_LaunchCrownSupremeCampaign"] = GuideVerdict.Rec("集权大帝必签：发起「王权至上」运动！"),
        ["Order_ConscriptionLevy_RemoveProvincialLevies"] = GuideVerdict.Rec("削藩防政变必签：废除贵族行省私兵！"),
        ["Order_SecurityIntel_RemoveProvincialPolice"] = GuideVerdict.Rec("削藩防政变必签：收归行省警察权！"),
        ["Order_RomusTorasPledgeOfAllegiance"] = GuideVerdict.Good("强化君主效忠，巩固集权"),

        // Golden Age Economy & Energy Diversification
        ["Economy_Resources_EsqirisGasFieldExpansion"] = GuideVerdict.Rec("黄金时代基石：扩建埃斯基里斯气田"),
        ["Economy_Resources_ZpanaHydroelectricDam"] = GuideVerdict.Rec("黄金时代基石：兹帕纳水电站，大幅补能"),
        ["Economy_Resources_ExpandMonqizPortShipyard"] = GuideVerdict.Rec("扩建蒙齐兹港，强军又兴商"),
        ["Economy_ConstructTopesConsumerIndustry"] = GuideVerdict.Rec("经济多元化：消费品工业，防资源依赖"),
        ["Economy_ConstructHavasConsumerIndustry"] = GuideVerdict.Rec("经济多元化：哈瓦斯消费工业"),
        ["Economy_Interventionism_ConstructSallabesConsumerIndustry"] = GuideVerdict.Rec("经济多元化：萨拉贝斯产业园+萨宗好感"),
        ["Economy_ConstructValenqirHeavyIndustrialPark"] = GuideVerdict.Rec("经济多元化：瓦伦基尔重工业园"),
        ["Economy_FormPorteDrazonStockExchange"] = GuideVerdict.Rec("黄金时代：组建证券交易所"),
        ["Economy_InvestInPharmaceuticals"] = GuideVerdict.Good("制药业投资，提升经济与韦伦谈判力"),
        ["Economy_InvestInTimberIndustry"] = GuideVerdict.Good("木材工业，提升经济与韦伦谈判力"),
        ["Economy_Resources_RaiseRRGStake"] = GuideVerdict.Rec("增持皇家黄金至45%，财源滚滚"),
        ["Economy_PorteDrazonTourismCampaign"] = GuideVerdict.Good("旅游宣传，提升经济与国际形象"),
        ["Economy_Misc_AncientRezenidCityRestoration"] = GuideVerdict.Good("发掘古城，+民意+托拉斯好感"),

        // Enlightened Welfare (开明大帝高民意防革命!)
        ["Welfare_HealthEducation_EstablishRomusTorasHospital"] = GuideVerdict.Rec("开明民生：罗穆斯·托拉斯医院"),
        ["Welfare_HealthEducation_FoundRomusTorasUniversity"] = GuideVerdict.Rec("开明民生：罗穆斯·托拉斯大学"),
        ["Welfare_HealthEducation_IncreaseWelfareFunding"] = GuideVerdict.Rec("增加医教拨款，大幅提升民生"),
        ["Welfare_Misc_PublicTransportInfraInvestment"] = GuideVerdict.Rec("公共交通基建，生活水平+2"),
        ["Welfare_Misc_AffordableHousingInitiative"] = GuideVerdict.Rec("穷人住房计划，显著安抚民心"),
        ["Welfare_FreeMedicine"] = GuideVerdict.Rec("免费医疗，大帝仁政+3生活水平"),
        ["Welfare_FreeMedicineCheaper"] = GuideVerdict.Rec("免费医疗，大帝仁政+3生活水平"),
        ["Economy_Interventionism_GasHeatingSubsidiesForCitizens"] = GuideVerdict.Good("冬季供暖补贴，大涨民意"),
        ["Welfare_Misc_TenantProtectionLaws"] = GuideVerdict.Good("租户保护法，加民意防动荡"),
        ["Welfare_Citizenship_WorkersRightsAllIndustries"] = GuideVerdict.Good("全行业劳工保护，加民意与莫雷拉好感"),

        // Diplomacy Helper
        ["Religion_RemoveGolcondistBlasphemyLaw"] = GuideVerdict.Rec("泛梅尔科帕关键：废除亵渎法拉拢德迪亚！"),

        // Traps / Anti-Route Decrees
        ["Welfare_Citizenship_ElectoralReform"] = GuideVerdict.Danger("选举改革偏离集权大帝线且大降权威"),
        ["Religion_WruhecismAsSoleFaith"] = GuideVerdict.Danger("引发教派暴力且偏离世俗开明大帝线"),
        ["Religion_RemoveStateReligion"] = GuideVerdict.Warn("废除国教重伤民意与传统贵族"),
        ["Economy_PrivatizeCrownLands"] = GuideVerdict.Danger("变卖王室土地重伤民生与民意，有兜底无需卖"),
        ["Economy_Taxes_IncreaseIncomeTax"] = GuideVerdict.Warn("加所得税大伤民意，有兜底不必加税"),
        ["Economy_Interventionism_AllowWelfarePrivatization"] = GuideVerdict.Warn("福利私有化伤民生"),
        ["Order_Military_LowerConscriptionAge"] = GuideVerdict.Warn("和平线无需强征18岁新兵伤民意"),
    };

    internal static GuideVerdict ClassifyDynamic(ChoiceScanResult scan, string menuText)
    {
        string text = menuText ?? "";

        // 1. Absolute lethal traps
        if (scan.SetsBool("RiziaDLC.Diplomacy_Pales_DeclareWar", true)
            || scan.SetsBool("RiziaDLC.Intention_Pales_DeclareWar", true)
            || scan.SetsBool("RiziaDLC.Diplomacy_Pales_PrepareForWar", true))
            return GuideVerdict.Danger("开战雷区！和平联姻线绝不对帕雷动武");
        if (scan.SetsBool("RiziaDLC.Diplomacy_Pales_Military_BlockDrillship", true)
            || scan.SetsBool("RiziaDLC.Diplomacy_Pales_Military_BlockDrillship_DeployedAfterAN", true))
            return GuideVerdict.Danger("海军封锁将引发冲突，破坏和平联姻！");
        if (scan.SetsBool("RiziaDLC.Ending_Coup_Azaro", true)
            || scan.SetsBool("RiziaDLC.Ending_Coup_Toras", true)
            || scan.SetsBool("RiziaDLC.Ending_Coup_Sazon", true)
            || scan.SetsBool("RiziaDLC.Ending_Coup_Reform", true)
            || scan.SetsBool("RiziaDLC.Ending_Revolution", true))
            return GuideVerdict.Danger("触发政变或革命失败结局！");
        if (scan.SetsBool("RiziaDLC.Reform_Path", true) || scan.SetsBool("RiziaDLC.PromiseToAbdicate", true))
            return GuideVerdict.Danger("偏离集权大帝线（将交出王权或退位）！");
        if (scan.SetsBool("RiziaDLC.Theocracy_Full", true))
            return GuideVerdict.Danger("偏离集权大帝线（转向神权国）");
        if (scan.SetsBool("RiziaDLC.Vina_Escapes", true) || scan.SetsBool("RiziaDLC.Vina_MarriageDecision_Rico", true))
            return GuideVerdict.Danger("维娜出逃！将彻底摧毁帕雷联姻");
        if (scan.SetsBool("RiziaDLC.Titus_Arrested", true) || scan.SetsBool("RiziaDLC.Hugo_Arrested", true) || scan.SetsBool("RiziaDLC.Hugo_Executed", true))
            return GuideVerdict.Danger("错抓忠臣，极易引爆宫廷政变！");
        if (scan.SetsBool("RiziaDLC.Intermerkopum_Failed", true))
            return GuideVerdict.Danger("泛梅尔科帕联盟流产！");

        // 2. High-value route milestones detected live via Veins FlowGraph!
        if (scan.SetsBool("RiziaDLC.Pales_Rizia_Unification", true))
            return GuideVerdict.Rec("帕雷和平并入里齐亚！大一统收官！");
        if (scan.SetsBool("RiziaDLC.AxelVina_Married_Official", true) || scan.SetsBool("RiziaDLC.Vina_MarriageDecision_Axel", true))
            return GuideVerdict.Rec("促成维娜与阿克塞尔联姻，和平大一统关键");
        if (scan.SetsBool("RiziaDLC.Diplomacy_Pales_IntermerkopumPotential", true)
            || scan.SetsBool("RiziaDLC.Diplomacy_Pales_IntermerkopumApproved", true)
            || scan.SetsBool("RiziaDLC.Diplomacy_Derdia_IntermerkopumPotential", true)
            || scan.SetsBool("RiziaDLC.Intermerkopum_Efforts", true)
            || scan.SetsBool("RiziaDLC.Policy_Diplomacy_Intermerkopum", true)
            || scan.SetsBool("RiziaDLC.Turn02_Diplomacy_Intention_Intermerkopum", true))
            return GuideVerdict.Rec("推进泛梅尔科帕大联盟！");
        if (scan.SetsBool("RiziaDLC.Focus_Government_Absolutism", true)
            || scan.SetsBool("RiziaDLC.HouseOfDelegates_Abolished", true)
            || scan.SetsBool("RiziaDLC.Policy_Law_Monarchy_Absolute", true))
            return GuideVerdict.Rec("确立绝对君主集权大帝路线！");
        if (scan.SetsBool("RiziaDLC.Diplomacy_Pales_GasField_Buy", true))
            return GuideVerdict.Rec("和平买断气田，铺垫联姻与能源自给");
        if (scan.SetsBool("RiziaDLC.ZilleReturn_Success", true))
            return GuideVerdict.Rec("和平收回齐勒！");
        if (scan.SetsBool("RiziaDLC.ZilleOwnership_RiziaImperii", true))
            return GuideVerdict.Rec("集权大帝：齐勒划归中央帝国省直辖");
        if (scan.SetsBool("RiziaDLC.Rusty_Arrested", true))
            return GuideVerdict.Rec("逮捕叛国者拉斯蒂，收回皇家黄金");

        // Live scene text check for AxelVina_Unity (Turn 10 beach peaceful unification!)
        if (scan.SceneName == "AxelVina_Unity" && (text.Contains("统一") || text.Contains("中央") || text.Contains("并入") || text.Contains("里齐亚")))
            return GuideVerdict.Rec("劝说帕雷和平并入里齐亚大一统！");
        if (scan.SceneName == "FPnT_PalesDukeVisit" && (text.Contains("联姻") || text.Contains("婚姻") || text.Contains("维娜")))
            return GuideVerdict.Rec("提议王室联姻，和平统一帕雷！");
        if (scan.SceneName == "FPnT_DukeVisit" && (text.Contains("托拉斯") || text.Contains("姓氏") || text.Contains("联姻")))
            return GuideVerdict.Rec("推动联姻并争取保留托拉斯姓氏");

        // 3. Warn on Titus suspicion or severe Vina/diplomacy damage (leave normal RP clean)
        if (scan.SumDelta("RiziaDLC.Titus_Suspicion") >= 2)
            return GuideVerdict.Warn("会大幅增加黄金卫队提图斯的疑心");
        if (scan.SumDelta("RiziaDLC.Relations_Vina") <= -2)
            return GuideVerdict.Warn("严重伤及父女感情，影响联姻");
        if (scan.SumDelta("RiziaDLC.Diplomacy_Pales_NegotiatingPower") <= -2)
            return GuideVerdict.Warn("明显恶化对帕雷关系");
        if (scan.SumDelta("RiziaDLC.Diplomacy_Morella_NegotiatingPower") <= -2)
            return GuideVerdict.Warn("明显恶化对莫雷拉关系");

        return GuideVerdict.None;
    }

    internal static List<(string label, bool done)> GetMilestones()
    {
        return new List<(string, bool)>
        {
            ("确立集权大帝路线（君主专制）", (LiveState.TryGetBool("RiziaDLC.Focus_Government_Absolutism", out bool r1a) && r1a) || (LiveState.TryGetBool("RiziaDLC.Policy_Law_Monarchy_Absolute", out bool r1b) && r1b)),
            ("和平买断奥雷乌斯气田", LiveState.TryGetBool("RiziaDLC.Diplomacy_Pales_GasField_Buy", out bool r2) && r2),
            ("维娜与帕雷大公王室联姻", (LiveState.TryGetBool("RiziaDLC.Vina_MarriageDecision_Axel", out bool r3a) && r3a) || (LiveState.TryGetBool("RiziaDLC.AxelVina_Married_Official", out bool r3b) && r3b)),
            ("和平收回齐勒", LiveState.TryGetBool("RiziaDLC.ZilleReturn_Success", out bool r4) && r4),
            ("削藩集权（废除行省私兵 / 解散代表院）", (LiveState.TryGetBool("RiziaDLC.Policy_RD_Order_RemoveProvincialLevies", out bool r5a) && r5a) || (LiveState.TryGetBool("RiziaDLC.HouseOfDelegates_Abolished", out bool r5b) && r5b)),
            ("组建「泛梅尔科帕联盟」", LiveState.TryGetBool("RiziaDLC.Policy_Diplomacy_Intermerkopum", out bool r6) && r6),
            ("帕雷和平归统大一统", LiveState.TryGetBool("RiziaDLC.Pales_Rizia_Unification", out bool r7) && r7),
        };
    }
}
