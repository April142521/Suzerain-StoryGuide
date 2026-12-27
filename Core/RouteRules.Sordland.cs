using System;
using System.Collections.Generic;

namespace SuzerainStoryGuide.Core;

internal static class SordlandRouteRules
{
    internal const string RouteTitle = "索德兰 · 民主改革 + 经济复兴 + 卫国战争大胜线";

    // Curated exact dialogue choice NodeIds (from db 91)
    internal static readonly Dictionary<string, GuideVerdict> CuratedChoices = new Dictionary<string, GuideVerdict>(StringComparer.Ordinal)
    {
        // === Prologue ===
        ["0x010000000000670F"] = GuideVerdict.Rec("开局+3财富，全程免受贿"),
        ["0x0100000000006715"] = GuideVerdict.Good("稳健中产开局"),
        ["0x01000000000067CE"] = GuideVerdict.Rec("经济学助推经济大复苏"),
        ["0x01000000000067C8"] = GuideVerdict.Good("法学利于说服大法官"),
        ["0x0100000000039EBA"] = GuideVerdict.Rec("远离极端组织，清白从政"),
        ["0x010000000002553F"] = GuideVerdict.Rec("人权背景利好外交与和解"),
        ["0x01000052000179D6"] = GuideVerdict.Rec("支持妻子，家庭和睦"),
        ["0x010000000005A1FE"] = GuideVerdict.Rec("重视家庭，奠定和睦结局"),
        ["0x0100000000007305"] = GuideVerdict.Rec("体面劝退，口碑更好"),
        ["0x0100000000007560"] = GuideVerdict.Warn("背刺手段易留污点"),
        ["0x0100000000007447"] = GuideVerdict.Rec("民主改革承诺，契合主线"),
        ["0x010000BD00001493"] = GuideVerdict.Good("轻松读小说首选"),

        // === Turn 1 ===
        ["0x0100000000057F17"] = GuideVerdict.Rec("开启民主改革主线"),
        ["0x01000000000581A7"] = GuideVerdict.Rec("明确走民主修宪路线"),
        ["0x01000000000581AE"] = GuideVerdict.Danger("独裁修宪，偏离民主主线"),
        ["0x01000000000122F1"] = GuideVerdict.Rec("自由市场，协同莱斯皮亚结盟"),
        ["0x01000000000753C4"] = GuideVerdict.Rec("自由市场，协同莱斯皮亚结盟"),
        ["0x0100000000012301"] = GuideVerdict.Warn("计划经济会阻碍莱斯皮亚结盟"),
        ["0x01000000000753CC"] = GuideVerdict.Warn("计划经济会阻碍莱斯皮亚结盟"),
        ["0x010000000002EEA3"] = GuideVerdict.Rec("L-1高铁协同工业与莱斯皮亚"),
        ["0x010000000002EE9B"] = GuideVerdict.Good("H-3公路备选，但L-1协同更强"),
        ["0x010000000002FA90"] = GuideVerdict.Warn("反民主，勿操控媒体"),
        ["0x010000000000BAEA"] = GuideVerdict.Good("拒绝寡头媒体交易，保持清廉无弹劾隐患"),
        ["0x0100000000027888"] = GuideVerdict.Good("拒绝寡头媒体交易，保持清廉无弹劾隐患"),
        ["0x010000000000BAF3"] = GuideVerdict.Warn("媒体腐败交易：大加民意但有弹劾丑闻风险"),
        ["0x0100000000075778"] = GuideVerdict.Danger("收受寡头贿赂属严重腐败，易引爆弹劾"),
        ["0x010000060000157C"] = GuideVerdict.Danger("收受寡头巨额贿赂属严重腐败，易引爆弹劾"),
        ["0x0100001700000D37"] = GuideVerdict.Danger("非法暗杀寡头属严重丑闻，违背清廉法治线"),
        ["0x0100001700000D3D"] = GuideVerdict.Danger("非法暗杀寡头属严重丑闻，违背清廉法治线"),
        ["0x0100000E00000061"] = GuideVerdict.Rec("支持莫妮卡，家庭和睦"),
        ["0x0100000E00000053"] = GuideVerdict.Warn("惹怒妻子"),
        ["0x0100000E0000005A"] = GuideVerdict.Warn("惹怒妻子"),

        // === Turn 2 ===
        ["0x0100000000094E52"] = GuideVerdict.Danger("紧急状态陷阱！直接锁死民主改革"),
        ["0x01000004000061A8"] = GuideVerdict.Rec("正式确立民主改革路线"),
        ["0x01000004000061A1"] = GuideVerdict.Danger("独裁线，偏离完美改革主线"),
        ["0x010000040000815C"] = GuideVerdict.Rec("外交谴责，占据国际道义高地"),
        ["0x0100005500005025"] = GuideVerdict.Good("利好后续里齐亚跨篇联动"),
        ["0x010000000000BDF4"] = GuideVerdict.Rec("安德霍尔按期完工不延期"),
        ["0x010000000000C3BD"] = GuideVerdict.Rec("安德霍尔按期完工不延期"),

        // === Turn 3 Gasom & EPA ===
        ["0x010000640000A883"] = GuideVerdict.Rec("单独投资加松，收益最高且保能源"),
        ["0x010000640000A877"] = GuideVerdict.Good("与里齐亚合投备选（联动彩蛋）"),
        ["0x010000640000A92D"] = GuideVerdict.Rec("改善工人住房医教，大加民意"),
        ["0x0100006500000A88"] = GuideVerdict.Rec("49%最稳：防能源危机又赚巨利"),
        ["0x010000640000A76F"] = GuideVerdict.Danger("彻底废除易引发能源价格危机"),
        ["0x0100006500000A96"] = GuideVerdict.Warn("10%会令加松破产且拖垮经济"),

        // === Turn 4 Tax, Education, Security, Reform ===
        ["0x0100000600049DB2"] = GuideVerdict.Rec("中小企业减税，拉动复苏与就业"),
        ["0x0100000600049CD2"] = GuideVerdict.Good("维持大企税率稳健平衡"),
        ["0x0100000600049CCB"] = GuideVerdict.Good("自由市场给大企减税，经济更猛"),
        ["0x0100000600047E09"] = GuideVerdict.Rec("推进现代化教育改革"),
        ["0x0100000600047FBB"] = GuideVerdict.Rec("保持教育国营，稳住民意与保守派"),
        ["0x0100000600047F7D"] = GuideVerdict.Warn("私有化教育易得罪保守派格洛丽亚"),
        ["0x010000C600000767"] = GuideVerdict.Warn("私有化教育易得罪保守派格洛丽亚"),
        ["0x0100000600049452"] = GuideVerdict.Rec("拨款司法部，准备组建反腐警察"),
        ["0x0100000600049B67"] = GuideVerdict.Rec("组建反腐警察(ACP)，清廉扳倒守旧派"),
        ["0x0100000600049B0E"] = GuideVerdict.Warn("秘密警察偏离清廉民主线"),
        ["0x010000030002DF22"] = GuideVerdict.Rec("两届任期，赢得改革派支持"),
        ["0x010000030002E01D"] = GuideVerdict.Rec("两届任期，赢得改革派支持"),

        // === Turn 5 Diplomacy, Police, Military, Festival ===
        ["0x010000060004DC5A"] = GuideVerdict.Rec("放宽移民，提振三省经济与好感"),
        ["0x010000060004DC61"] = GuideVerdict.Warn("收紧移民伤经济且惹怒阿格诺利亚"),
        ["0x010000060004A512"] = GuideVerdict.Danger("马丁怕狗！送狗直接恶化谈判"),
        ["0x010000060004A7B3"] = GuideVerdict.Rec("友好谈判，争取优惠贸易"),
        ["0x0100000300031128"] = GuideVerdict.Rec("承认赫吉岛换取低价钢材与盟约"),
        ["0x01000003000311CD"] = GuideVerdict.Rec("签阿格诺利亚贸易协定"),
        ["0x010000060004A8CA"] = GuideVerdict.Rec("与阿格诺利亚结盟，卫国战强援"),
        ["0x010000060004C3D3"] = GuideVerdict.Rec("拒绝捕熊屠杀，保人权与莱斯皮亚结盟"),
        ["0x010000060004C33A"] = GuideVerdict.Danger("全面参与捕熊将破坏布尔德和解与莱斯皮亚盟约"),
        ["0x010000650000D112"] = GuideVerdict.Danger("全面参与捕熊将破坏布尔德和解与莱斯皮亚盟约"),
        ["0x010000040000A0B1"] = GuideVerdict.Rec("反腐查守旧派，拔除霍克与莉亚斯"),
        ["0x0100000000020DB0"] = GuideVerdict.Rec("军队现代化！卫国战争必胜第一环"),
        ["0x0100000000020DB6"] = GuideVerdict.Warn("走伊奥塞夫钳形攻势应选现代化而非扩军"),
        ["0x010000000009B1EA"] = GuideVerdict.Rec("坚定支持妻子，保家庭和睦"),
        ["0x010000000009B1F1"] = GuideVerdict.Rec("坚定支持妻子，保家庭和睦"),
        ["0x010000000009BBA6"] = GuideVerdict.Rec("坚定支持妻子，保家庭和睦"),
        ["0x010000000009B20A"] = GuideVerdict.Danger("严重伤害莫妮卡，易导致离婚"),
        ["0x010000000009BBB4"] = GuideVerdict.Danger("严重伤害莫妮卡，易导致离婚"),

        // === Turn 6 Military Reform, Health, 2nd Mega, Bergia ===
        ["0x010000000004F454"] = GuideVerdict.Rec("取消征兵建精锐职业军！卫国战必胜第二环"),
        ["0x0100000D000005AD"] = GuideVerdict.Rec("取消征兵建精锐职业军！卫国战必胜第二环"),
        ["0x010000000004F6B7"] = GuideVerdict.Danger("现代精兵路线保留征兵会导致战争失利"),
        ["0x010000000004F5CF"] = GuideVerdict.Rec("陆军现代化，配合莱斯皮亚空军最稳"),
        ["0x010000000004F5D7"] = GuideVerdict.Good("空军现代化也可赢"),
        ["0x010000030003C243"] = GuideVerdict.Rec("安德霍尔按期完工"),
        ["0x010000060004E364"] = GuideVerdict.Rec("保持医疗国营，稳住民意与保守派"),
        ["0x010000C60000074D"] = GuideVerdict.Danger("私有化医疗会让格洛丽亚撤回修宪支持"),
        ["0x010000C600000781"] = GuideVerdict.Danger("私有化医疗会让格洛丽亚撤回修宪支持"),
        ["0x010000060004E3D7"] = GuideVerdict.Rec("改善农村医疗，+2民意大好"),
        ["0x010000060007BF64"] = GuideVerdict.Rec("改善农村医疗，+2民意大好"),
        ["0x010000510003010B"] = GuideVerdict.Rec("废除贝吉亚特区走中央统合，稳妥和解"),
        ["0x0100006300002E73"] = GuideVerdict.Rec("废除贝吉亚特区走中央统合，稳妥和解"),
        ["0x0100005100014F98"] = GuideVerdict.Warn("强加6/7条修正案极易激怒保守派，谨慎"),
        ["0x0100005100014FA7"] = GuideVerdict.Warn("强加6/7条修正案极易激怒保守派，谨慎"),

        // === Turn 7 Economy, Vote, Lespia, Family ===
        ["0x01000006000580B3"] = GuideVerdict.Rec("适度私有化（切忌全卖国营SSC）"),
        ["0x0100000600057C93"] = GuideVerdict.Rec("拒绝寡头威胁，保持清廉"),
        ["0x0100000600051C22"] = GuideVerdict.Rec("带上谢尔盖好运符！关键时刻救命"),
        ["0x01000006000575CB"] = GuideVerdict.Rec("与莱斯皮亚谈判结盟，卫国战最强盟友"),
        ["0x010000060005FA90"] = GuideVerdict.Rec("与莱斯皮亚正式结盟！卫国战稳了"),
        ["0x010000030004D463"] = GuideVerdict.Rec("依法弹劾腐败大法官霍克"),
        ["0x0100000E00001718"] = GuideVerdict.Rec("送儿子去哈卡德留学，安全又成才"),
        ["0x0100000E0000170E"] = GuideVerdict.Rec("送儿子去哈卡德留学，安全又成才"),
        ["0x0100000E0000164C"] = GuideVerdict.Warn("送军校在卫国战有前线风险"),
        ["0x0100000E00001653"] = GuideVerdict.Danger("让儿子参军在前线可能阵亡！"),

        // === Turn 8 Scandal, Gendarmerie, Women, Bluds, Pandemic ===
        ["0x0100000E00003EEF"] = GuideVerdict.Rec("立刻调查间谍利维娅"),
        ["0x0100000E00003F5B"] = GuideVerdict.Rec("立刻调查间谍利维娅"),
        ["0x0100000E00005AD8"] = GuideVerdict.Rec("坦诚共担责任，体面保住彼得"),
        ["0x0100003100005C81"] = GuideVerdict.Rec("坦诚共担责任，体面保住彼得"),
        ["0x0100000E00005C3E"] = GuideVerdict.Danger("暗杀丑闻将引爆弹劾与政变"),
        ["0x0100000E00005C36"] = GuideVerdict.Danger("非法灭口违背清廉法治线"),
        ["0x010000060007414C"] = GuideVerdict.Danger("致命雷区！宪兵队必须留在军方，移交内政部会打输战争！"),
        ["0x01000006000569DA"] = GuideVerdict.Rec("颁布妇女解放法，大加民主与妻子好感"),
        ["0x0100000600060AED"] = GuideVerdict.Rec("全力采购抗疫物资，彻底遏制疫情"),
        ["0x0100000600060B1C"] = GuideVerdict.Rec("全力采购抗疫物资，彻底遏制疫情"),
        ["0x0100000300055A17"] = GuideVerdict.Rec("同意成立少数民族委员会，达成民族和解"),
        ["0x0100000300055AB7"] = GuideVerdict.Rec("支持少数民族权利法案，达成民族和解"),
        ["0x0100000300055ABF"] = GuideVerdict.Rec("签少数民族权利法令，达成民族和解"),
        ["0x01000003000514A5"] = GuideVerdict.Rec("继续反腐深挖守旧派，直捣莉亚斯"),
        ["0x01000003000515B8"] = GuideVerdict.Rec("继续反腐深挖守旧派，直捣莉亚斯"),

        // === Turn 9 Old Guard Trial, Rumburg Incident ===
        ["0x01000006000B29BC"] = GuideVerdict.Rec("依法起诉霍克与莉亚斯，清除守旧派"),
        ["0x01000006000B2A00"] = GuideVerdict.Rec("精准起诉主谋，稳固大选前局势"),
        ["0x010000060007D535"] = GuideVerdict.Good("偿还学生贷款，民意飙升"),
        ["0x010000060007D53D"] = GuideVerdict.Good("发失业补助，民意大涨"),
        ["0x010000060007D545"] = GuideVerdict.Rec("住房援助，民生大赞"),
        ["0x01000006000790C3"] = GuideVerdict.Rec("强硬备战！开启卫国战争线"),
        ["0x01000006000790D5"] = GuideVerdict.Rec("以眼还眼强硬回击，展示实力"),
        ["0x01000006000793DF"] = GuideVerdict.Rec("批准反击行动"),
        ["0x0100001300002908"] = GuideVerdict.Rec("批准反击行动"),
        ["0x010000060007956D"] = GuideVerdict.Rec("组织阅兵展现军威"),
        ["0x01000006000790CB"] = GuideVerdict.Warn("软弱退让会偏离卫国战争线"),

        // === Turn 10 Queen Phone & War Room (VICTORY FORMULA!) ===
        ["0x0100000600081D90"] = GuideVerdict.Rec("霸气回绝割地，正面迎战伦堡！"),
        ["0x0100000600081DA0"] = GuideVerdict.Rec("霸气宣战！战场见真章！"),
        ["0x0100000600081E43"] = GuideVerdict.Rec("誓死保卫国土，迎战伦堡！"),
        ["0x0100003000001009"] = GuideVerdict.Rec("必胜第一阶段：伊奥塞夫钳形攻势！"),
        ["0x0100003000001002"] = GuideVerdict.Danger("必败陷阱！现代化精兵不可死守阵地"),
        ["0x0100003000001010"] = GuideVerdict.Danger("必败陷阱！钳形攻势才配精兵"),
        ["0x0100003000001616"] = GuideVerdict.Danger("必败陷阱！二阶段应直取伦堡首都索恩堡，勿攻多姆"),
    };

    // All 22 Sordland Bills: true = Recommend Sign, false = Recommend Veto
    internal static readonly Dictionary<string, (bool sign, string reason)> CuratedBills = new Dictionary<string, (bool, string)>(StringComparer.Ordinal)
    {
        ["Turn01_Bill_CampaignFinance"] = (false, "反民主且压制反对党，改革线推荐否决"),
        ["Turn02_Bill_TourismCulture"] = (true, "极佳投资，拉动格鲁尼经济与民意"),
        ["Turn03_Bill_GreenGruniDev"] = (true, "提升格鲁尼生态与民意，有兜底放心签"),
        ["Turn04_Bill_WorkersRights"] = (true, "平息动荡、大涨民意且杜绝工地罢工"),
        ["Turn05_Bill_ReligiousHarmony"] = (false, "压迫布尔德人，严重破坏民族和解，务必否决"),
        ["Turn06_Bill_CentralBankReinforcement"] = (true, "金融稳定器，防范经济危机"),
        ["Turn06_Bill_EnergyInflation"] = (true, "稳定能源通胀并+2民意，推荐签署"),
        ["Turn07_Bill_LanguageBill"] = (false, "激化民族矛盾，破坏布尔德和解，务必否决"),
        ["Turn08_Bill_DisabilityBenefit"] = (true, "民生好法案，大涨民意"),
        ["Turn08_Bill_HarsherSecurity"] = (false, "伤经济又倒退民主，推荐否决"),
        ["Turn08_Bill_SpecialZone_Centralization"] = (true, "废除贝吉亚特区并统一管理，最稳妥和解"),
        ["Turn08_Bill_SpecialZone_Autonomy"] = (true, "赋予贝吉亚自治也能和解，中央统合更稳"),
        ["Turn08_Bill_TobaccoTax"] = (false, "重伤民意与经济，预算有兜底不必加税"),
        ["Turn09_Bill_AlcoholTax"] = (false, "伤民意与经济，预算有兜底不必加税"),
        ["Turn09_Bill_BanProstitution"] = (false, "伤民意与经济，推荐否决"),
        ["Turn09_Bill_BludishCommission"] = (true, "达成布尔德民族和解的关键法案，必签！"),
        ["Turn09_Bill_ChildBenefit"] = (true, "大涨民意的民生福利，推荐签署"),
        ["Turn09_Bill_FreeTransportation"] = (true, "拉动经济+3民意，有兜底直接爽签"),
        ["Turn09_Bill_LighterSecurity"] = (true, "自由法案，加民主、民意与布尔德好感"),
        ["Turn09_Bill_LuxuryTax"] = (false, "伤经济与民意，有兜底不必加税"),
        ["Turn09_Bill_StrongWomensRights"] = (true, "里程碑级妇女解放法，民主线必签！"),
        ["Turn09_Bill_WomensRights"] = (true, "保障妇女权益，推进民主改革"),
    };

    // Panel / MultiChoice / Carousel options
    internal static readonly Dictionary<string, GuideVerdict> CuratedPanels = new Dictionary<string, GuideVerdict>(StringComparer.Ordinal)
    {
        ["Option_Family_Wealthy"] = GuideVerdict.Rec("开局+3个人财富，全程清廉免受贿"),
        ["Option_Family_Middle"] = GuideVerdict.Good("稳健中产出身"),
        ["Option_CampaignPromise_DemocraticReforms"] = GuideVerdict.Rec("民主改革承诺，契合主线"),
        ["Option_FormativeYearsAnton_EasyLife"] = GuideVerdict.Good("轻松读小说首选"),
        ["Option_Budget_Military_Increase"] = GuideVerdict.Rec("卫国战争必选：扩充军费！"),
        ["Option_Budget_Military_Maintain"] = GuideVerdict.Warn("卫国战争强烈建议扩充军费而非维持"),
        ["Option_Budget_Military_Decrease"] = GuideVerdict.Danger("削减军费将导致卫国战争惨败或政变！"),
        ["Option_Budget_Security_Increase"] = GuideVerdict.Rec("扩充执法预算，用于组建反腐警察"),
        ["Option_Budget_Security_Maintain"] = GuideVerdict.Good("维持可行，但扩充才能建反腐警察"),
        ["Option_Budget_Security_Decrease"] = GuideVerdict.Warn("削减执法预算不利维持治安"),
        ["Option_Budget_Healthcare_Increase"] = GuideVerdict.Rec("增加医疗预算，防疫情危机并大涨民意"),
        ["Option_Budget_Healthcare_Maintain"] = GuideVerdict.Good("维持可行，但有兜底建议扩充防疫情"),
        ["Option_Budget_Healthcare_Decrease"] = GuideVerdict.Danger("削减医疗会重伤民意且疫情失控"),
        ["Option_Budget_Education_Increase"] = GuideVerdict.Rec("增加教育预算，推动经济复苏"),
        ["Option_Budget_Education_Maintain"] = GuideVerdict.Good("维持可行，但有兜底建议扩充促复苏"),
        ["Option_Budget_Education_Decrease"] = GuideVerdict.Warn("削减教育拖累经济与民意"),
        ["Option_Nationalization_BergiaSteel_FullState"] = GuideVerdict.Warn("国有化偏离自由市场，不利莱斯皮亚结盟"),
        ["Option_Nationalization_BergiaSteel_MajorityState"] = GuideVerdict.Warn("国有化偏离自由市场，不利莱斯皮亚结盟"),
        ["Option_Nationalization_HOS_FullState"] = GuideVerdict.Warn("国有化偏离自由市场，不利莱斯皮亚结盟"),
        ["Option_Nationalization_HOS_MajorityState"] = GuideVerdict.Warn("国有化偏离自由市场，不利莱斯皮亚结盟"),
        ["Option_Privatization_Nedam_MajorPrivate"] = GuideVerdict.Rec("出售内达姆多数股，获利又不激怒保守派"),
        ["Option_Privatization_Nedam_MinorPrivate"] = GuideVerdict.Good("稳健小幅私有化"),
        ["Option_Privatization_SSC_FullState"] = GuideVerdict.Rec("保住国营SSC，稳住格洛丽亚的修宪票"),
        ["Option_Privatization_SSC_MinorPrivate"] = GuideVerdict.Good("小幅私有化SSC仍可稳住格洛丽亚"),
        ["Option_Privatization_SSC_FullPrivate"] = GuideVerdict.Danger("全卖SSC会激怒格洛丽亚导致修宪跑票！"),
        ["Option_Privatization_SSC_MajorPrivate"] = GuideVerdict.Danger("大卖SSC会激怒格洛丽亚导致修宪跑票！"),
        ["Turn01_Decision_InfrastructureProject#0"] = GuideVerdict.Rec("批准首项基建投资，启动复苏"),
        ["Turn01_Decision_PersonalInvestment#2"] = GuideVerdict.Rec("满仓投资安德霍尔，后期合法致富"),
        ["Turn02_Decision_EconomicRelief#0"] = GuideVerdict.Rec("发放纾困支票，安抚民心降动荡"),
        ["Turn02_Decision_EconomicRelief#1"] = GuideVerdict.Good("企业纾困（自由市场协同）"),
        ["Turn02_Decision_Funeral#0"] = GuideVerdict.Rec("出席葬礼，降低动荡"),
        ["Turn02_Decision_StatusReaction#1"] = GuideVerdict.Rec("亲赴各地慰问，降动荡+2民意"),
        ["Turn02_Decision_StatusReaction#0"] = GuideVerdict.Good("呼吁克制，温和降动荡"),
        ["Turn02_Decision_StatusReaction#2"] = GuideVerdict.Warn("强硬威胁会激化动荡"),
        ["Turn02_Decision_StatusReaction#3"] = GuideVerdict.Warn("扩警强压会加剧动荡"),
        ["Turn03_Decision_StabilityOrder#3"] = GuideVerdict.Rec("不封禁组织，维护民主形象"),
        ["Turn03_Decision_StabilityOrder#2"] = GuideVerdict.Warn("全禁重伤民主与经济"),
        ["Turn04_Decision_GruniRuralDevelopment#0"] = GuideVerdict.Rec("农场扩张补贴，格鲁尼经济+2"),
        ["Turn04_Decision_RegionalInvestment#1"] = GuideVerdict.Rec("投资洛伦，+2民意并协同工业"),
        ["Turn04_Decision_RegionalInvestment#0"] = GuideVerdict.Good("投资贝吉亚，拉动经济与布尔德好感"),
        ["Turn05_Decision_FinancialAid_Arcasia#0"] = GuideVerdict.Good("可拿经援（注意后期绝不加入ATO！）"),
        ["Turn05_Decision_FinancialAid_Both#0"] = GuideVerdict.Good("可拿经援（注意后期绝不加入ATO！）"),
        ["Turn05_Decision_RumburgBorderReinforcement#0"] = GuideVerdict.Rec("增援伦堡边境防线"),
        ["Turn06_Decision_Megaproject#1"] = GuideVerdict.Rec("康里亚特工业园：与L-1高铁强协同！"),
        ["Turn06_Decision_Megaproject#2"] = GuideVerdict.Good("莫纳港：与洛伦投资强协同"),
        ["Turn06_Decision_Investment2CompanyChoice#0"] = GuideVerdict.Rec("安德霍尔按期完工"),
        ["Turn06_Decision_Lobbying#2"] = GuideVerdict.Rec("4财富全力游说，确保修宪高票通过！"),
        ["Turn07_Decision_RumburgWhistleblower#0"] = GuideVerdict.Rec("庇护吹哨人！国联揭核孤立伦堡关键"),
        ["Turn08_Decision_AschrafRequest#0"] = GuideVerdict.Rec("批准纪念活动，推进布尔德和解"),
        ["Turn08_Decision_AschrafRequest#1"] = GuideVerdict.Danger("禁止活动将彻底激化布尔德矛盾"),
        ["Turn08_Decision_HealthcareSpending#2"] = GuideVerdict.Rec("免费眼科/牙科检查，+3民意"),
        ["Turn08_Decision_HealthcareSpending#3"] = GuideVerdict.Rec("免费牙科护理，+3民意"),
        ["Turn08_Decision_IndustrialExpansion#3"] = GuideVerdict.Rec("军工扩张！大幅增强卫国战争胜算"),
        ["Turn08_Decision_IndustrialExpansion#4"] = GuideVerdict.Rec("军工扩张！大幅增强卫国战争胜算"),
        ["Turn08_Decision_IndustrialExpansion#2"] = GuideVerdict.Good("电子工业扩张，协同康里亚特大复苏"),
        ["Turn08_Decision_IronLung#0"] = GuideVerdict.Rec("采购铁肺设备，保民意抗疫"),
        ["Turn08_Decision_ScholarshipProgram#0"] = GuideVerdict.Rec("启动奖学金，+2民意"),
        ["Turn09_Decision_RumburgPeaceSummit#0"] = GuideVerdict.Danger("赔款求和将取消卫国战争且重伤民意！"),
    };

    // Sordland Presidential Decrees
    internal static readonly Dictionary<string, GuideVerdict> CuratedDecrees = new Dictionary<string, GuideVerdict>(StringComparer.Ordinal)
    {
        ["Decree_Default_BergiaSpecialZone_Centralization"] = GuideVerdict.Rec("废除贝吉亚特区，稳妥推进和解"),
        ["Decree_Default_RuralEducationInstitutes"] = GuideVerdict.Rec("农村教育机构，惠民提振经济"),
        ["Decree_Weak_FreePrescriptionMedicine_Default"] = GuideVerdict.Rec("免费处方药，大涨民意"),
        ["Decree_Weak_LowerRetirementAge"] = GuideVerdict.Good("降低退休年龄，惠民加民意"),
        ["Decree_Default_PrivatePrisons"] = GuideVerdict.Warn("私营监狱有损进步形象"),
        ["Decree_Default_EnactVAT"] = GuideVerdict.Warn("有预算兜底不必加税伤民意"),
    };

    /// <summary>
    /// Dynamic semantic classifier using LIVE scanned Lua mutations + menu text (catches Constitutional Drafting,
    /// War Room Phase 2 Thornbourgh Rush, Superpower NATO/CSP nuclear trap, and any non-curated dialogue lines!).
    /// </summary>
    internal static GuideVerdict ClassifyDynamic(ChoiceScanResult scan, string menuText)
    {
        string text = menuText ?? "";

        // 1. Absolute lethal traps
        if (scan.SetsBool("BaseGame.Joined_ATO", true) || scan.SetsBool("BaseGame.Joined_CSP", true))
            return GuideVerdict.Danger("核战雷区！卫国战线绝不可加入超级大国阵营");
        if (scan.SetsBool("BaseGame.Ending_WorldWar", true))
            return GuideVerdict.Danger("触发全面核战结局！");
        if (scan.SetsBool("BaseGame.Ending_Coup", true) || scan.SetsBool("BaseGame.Ending_ImpeachmentTrial", true))
            return GuideVerdict.Danger("触发政变或弹劾失败结局！");
        if (scan.SetsBool("BaseGame.Ending_Exile", true) || scan.SetsBool("BaseGame.Exile_LeaveNow", true))
            return GuideVerdict.Danger("直接流亡结束游戏！");
        if (scan.SetsBool("BaseGame.Rumburg_GivenEstordAndNarbel", true))
            return GuideVerdict.Danger("割地屈辱投降，彻底偏离卫国战线！");
        if (scan.SetsBool("BaseGame.Turn08_SnO_Gendarmerie_Interior", true))
            return GuideVerdict.Danger("移交宪兵队会大幅削弱卫国战争战力！");
        if (scan.SetsBool("BaseGame.Reform_Dictator_Path", true) || scan.SetsBool("BaseGame.Reform_Autocrat_Path", true))
            return GuideVerdict.Danger("偏离民主改革主线！");
        if (scan.SetsBool("BaseGame.Relations_Monica_Divorce", true) || scan.SetsBool("BaseGame.Relations_Monica_Slapped", true))
            return GuideVerdict.Danger("导致婚姻破裂！");
        if (scan.SetsBool("BaseGame.Turn07_SecretState_Kill_FrensRicter", true)
            || scan.SetsBool("BaseGame.Turn07_SecretState_Kill_KesaroKibener", true)
            || scan.SetsBool("BaseGame.Turn07_SecretState_Kill_OrsoHawker", true)
            || scan.SetsBool("BaseGame.Killed_MarcelKoronti", true)
            || scan.SetsBool("BaseGame.Turn09_A_Investigation_Oligarchs_Kill_Tusk", true)
            || scan.SetsBool("BaseGame.Turn08_SecondScandal_SecretState_Kill_Livia", true)
            || scan.SetsBool("BaseGame.Turn08_SecondScandal_SecretState_Kill_Petr", true))
            return GuideVerdict.Danger("暗杀违法丑闻，破坏清廉法治线");

        // 1.2. Corruption, Bribery & Scandal Deals (clean democratic path protection)
        if (scan.SetsBool("BaseGame.Accepted_MediaDeal", true))
            return GuideVerdict.Warn("媒体腐败交易：大加民意但有弹劾丑闻风险");
        if (scan.SetsBool("BaseGame.Relations_Albin_Bribed", true)
            || scan.SetsBool("BaseGame.Relations_Frens_Bribed", true))
            return GuideVerdict.Danger("行贿议员属严重腐败，易引爆议会弹劾");
        if (scan.SetsBool("BaseGame.Relations_Albin_PromisedVP", true))
            return GuideVerdict.Warn("许诺副总统换票，爽约将遭反水");
        if (scan.SetsBool("BaseGame.Turn07_A_Marcel_OwnershipDeal", true)
            || scan.SetsBool("BaseGame.Turn07_GrantedShares_MarcelKoronti", true)
            || scan.SetsBool("BaseGame.Turn07_GrantedShares_WalterTusk", true)
            || scan.SetsBool("BaseGame.Turn07_GrantedShares_WalterAndMarcelEqually", true))
            return GuideVerdict.Danger("内幕交易向寡头分股属严重腐败，切忌！");
        if (scan.SetsBool("BaseGame.Turn08_SnO_EstordRaid_MarcelTippedOff", true)
            || scan.SetsBool("BaseGame.Turn08_SnO_KorontiInvestigationStopped", true))
            return GuideVerdict.Danger("包庇寡头通风报信，严重破坏清廉线");
        if (scan.SetsBool("BaseGame.LeakedScandal_Franc_StateUniversity", true))
            return GuideVerdict.Warn("走后门送儿子进国立大学会爆裙带丑闻");
        if (scan.SetsBool("BaseGame.Autocrat_YoungSords_NFP_Deal", true))
            return GuideVerdict.Danger("勾结极右翼组织，破坏民主与民族和解");
        if (scan.SetsBool("BaseGame.Turn08_SecondScandal_DenyEverything", true)
            || scan.SetsBool("BaseGame.Turn08_SecondScandal_BlamePetrForLeak", true))
            return GuideVerdict.Warn("推卸隐瞒易激化间谍丑闻，坦诚共担最稳");

        // 1.5. Turn 1 Election Campaign Promises (PagedDecisionPanel — matches Lua vars + EN/ZH fallback)
        bool isPanelKey = !string.IsNullOrEmpty(scan.NodeId) && !scan.NodeId.StartsWith("0x", StringComparison.OrdinalIgnoreCase);
        if (scan.SetsBool("BaseGame.Policy_Economy_PromoteMarket", true)
            || scan.SetsBoolContaining("Promise_Economy_Market", true)
            || scan.SetsBool("BaseGame.Turn01_EnT_Economy_Market", true)
            || (isPanelKey && (text.Contains("促进市场经济") || text.IndexOf("Market Economy", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Promote a Market", StringComparison.OrdinalIgnoreCase) >= 0)))
            return GuideVerdict.Rec("配合莱斯皮亚结盟与经济大复苏");
        if (scan.SetsBool("BaseGame.Policy_Economy_PromotePlanned", true)
            || scan.SetsBoolContaining("Promise_Economy_Planned", true)
            || scan.SetsBool("BaseGame.Turn01_EnT_Economy_Planned", true)
            || (isPanelKey && (text.Contains("促进计划经济") || text.IndexOf("Planned Economy", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Promote a Planned", StringComparison.OrdinalIgnoreCase) >= 0)))
            return GuideVerdict.Warn("计划经济会阻碍莱斯皮亚结盟");
        if (scan.SetsBool("BaseGame.Policy_Diplomacy_Neutrality", true)
            || scan.SetsBoolContaining("Promise_Diplomacy_Neutral", true)
            || (isPanelKey && (text.Contains("保持中立") || text.Contains("不结盟") || text.IndexOf("Keep Sordland neutral", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Maintain neutrality", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Stay Neutral", StringComparison.OrdinalIgnoreCase) >= 0)))
            return GuideVerdict.Rec("卫国战线最稳：不入ATO/CSP避开核战");
        if (scan.SetsBoolContaining("Promise_Diplomacy_West", true)
            || (isPanelKey && (text.Contains("向西方靠拢") || text.Contains("西方阵营") || text.IndexOf("Align with the West", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Western Bloc", StringComparison.OrdinalIgnoreCase) >= 0)))
            return GuideVerdict.Good("偏西方备选（切记后期绝不入ATO）");
        if (scan.SetsBool("BaseGame.Promise_Diplomacy_East", true)
            || scan.SetsBoolContaining("Promise_Diplomacy_East", true)
            || (isPanelKey && (text.Contains("向东方靠拢") || text.Contains("东方阵营") || text.IndexOf("Align with the East", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Eastern Bloc", StringComparison.OrdinalIgnoreCase) >= 0)))
            return GuideVerdict.Warn("亲东方会阻碍莱斯皮亚结盟");
        if (scan.SetsBool("BaseGame.Promise_Immigration_Relaxed", true)
            || scan.SetsBool("BaseGame.Policy_Diplomacy_RelaxedImmigration", true)
            || (isPanelKey && (text.Contains("放宽移民") || text.Contains("宽松移民") || text.Contains("保持宽松") || text.IndexOf("Relaxed Immigration", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Keep Immigration Relaxed", StringComparison.OrdinalIgnoreCase) >= 0)))
            return GuideVerdict.Rec("提振经济并利好阿格诺利亚盟约");
        if (scan.SetsBool("BaseGame.Promise_Immigration_Tighten", true)
            || scan.SetsBool("BaseGame.Policy_Diplomacy_TightenedImmigration", true)
            || (isPanelKey && (text.Contains("收紧移民") || text.Contains("限制移民") || text.IndexOf("Tighten Immigration", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Tightened Immigration", StringComparison.OrdinalIgnoreCase) >= 0)))
            return GuideVerdict.Warn("收紧移民伤经济且惹怒阿格诺利亚");
        if (scan.SetsBoolContaining("Promise_TermFocus_Military", true)
            || (isPanelKey && (scan.NodeId.IndexOf("Focus", StringComparison.OrdinalIgnoreCase) >= 0 || scan.NodeId.IndexOf("Promise", StringComparison.OrdinalIgnoreCase) >= 0) && (text.Contains("军队") || text.Contains("军方") || text.IndexOf("Military", StringComparison.OrdinalIgnoreCase) >= 0)))
            return GuideVerdict.Rec("呼应卫国战争，扩充军费100%兑现承诺");
        if (scan.SetsBool("BaseGame.Promise_TermFocus_Health", true)
            || scan.SetsBoolContaining("Promise_TermFocus_Health", true)
            || scan.SetsBoolContaining("Promise_TermFocus_Education", true)
            || scan.SetsBoolContaining("Promise_TermFocus_Law", true)
            || scan.SetsBoolContaining("Promise_TermFocus_Security", true))
            return GuideVerdict.Good("有预算兜底，扩资四部门均可兑现承诺");

        // 2. Constitutional Drafting live instructions (PagedDecisionPanel & dialogues)
        if (scan.SetsBool("BaseGame.Reform_Law_Veto_Limited", true))
            return GuideVerdict.Rec("修宪推荐：议会2/3可推翻否决");
        if (scan.SetsBool("BaseGame.Reform_Law_Veto_Removed", true))
            return GuideVerdict.Good("完全取消否决也可，2/3推翻更稳");
        if (scan.SetsBool("BaseGame.Reform_Law_Veto_Default", true) || scan.SetsBool("BaseGame.Reform_Law_Veto_Loophole", true))
            return GuideVerdict.Warn("保留绝对否决难获改革派支持");
        if (scan.SetsBool("BaseGame.Reform_Law_Impeachment_Assembly", true))
            return GuideVerdict.Rec("修宪推荐：议会与高院共同弹劾");
        if (scan.SetsBool("BaseGame.Reform_Law_Impeachment_Removed", true) || scan.SetsBool("BaseGame.Reform_Law_Impeachment_Harder", true))
            return GuideVerdict.Warn("削弱总统弹劾机制偏离民主线");
        if (scan.SetsBool("BaseGame.Reform_Law_Impeachment_Default", true))
            return GuideVerdict.Warn("保留高院独自弹劾不利民主改革");
        if (scan.SetsBool("BaseGame.Reform_Law_Ministers_ConfidenceVote", true))
            return GuideVerdict.Rec("修宪推荐：部长需议会信任投票");
        if (scan.SetsBool("BaseGame.Reform_Law_Ministers_Assembly", true))
            return GuideVerdict.Good("议会直接任命，高度民主备选");
        if (scan.SetsBool("BaseGame.Reform_Law_Ministers_Default", true))
            return GuideVerdict.Warn("未改革部长任命机制，民主力度偏弱");
        if (scan.SetsBool("BaseGame.Reform_Law_Threshold_8", true))
            return GuideVerdict.Rec("修宪推荐：8%门槛，兼顾保守派与改革派");
        if (scan.SetsBool("BaseGame.Reform_Law_Threshold_Default", true))
            return GuideVerdict.Good("维持10%也可稳住保守派格洛丽亚");
        if (scan.SetsBool("BaseGame.Reform_Law_Threshold_3", true))
            return GuideVerdict.Warn("3%门槛易激怒格洛丽亚导致保守派跑票");
        if (scan.SetsBool("BaseGame.Reform_Law_Threshold_15", true))
            return GuideVerdict.Danger("提高门槛至15%严重偏离民主线");
        if (scan.SetsBool("BaseGame.Reform_Law_Decrees_Default", true))
            return GuideVerdict.Rec("修宪推荐：维持现行总统令权限");
        if (scan.SetsBool("BaseGame.Reform_Law_Decrees_Weaker", true))
            return GuideVerdict.Good("需授权法，极受改革派欢迎");
        if (scan.SetsBool("BaseGame.Reform_Law_Decrees_Removed", true))
            return GuideVerdict.Warn("废除总统令会失去后期好用法令");
        if (scan.SetsBool("BaseGame.Reform_Law_Decrees_Stronger", true))
            return GuideVerdict.Danger("扩权易引爆保守派与改革派双重反对");
        if (scan.SetsBool("BaseGame.Reform_Law_TermLimits_2", true))
            return GuideVerdict.Rec("修宪推荐：两届任期限制");
        if (scan.SetsBool("BaseGame.Reform_Law_TermLimits_Default", true))
            return GuideVerdict.Warn("不限任期难获改革派支持");
        if (scan.SetsBool("BaseGame.Reform_Law_Judges_Impeachment_Assembly", true))
            return GuideVerdict.Rec("修宪推荐：议会可弹劾腐败大法官");
        if (scan.SetsBool("BaseGame.Reform_Law_Judges_Impeachment_President", true))
            return GuideVerdict.Danger("总统单方面罢免法官属独裁条款");
        if (scan.SetsBool("BaseGame.Reform_Law_Judges_Impeachment_Default", true))
            return GuideVerdict.Warn("保留豁免权将无法弹劾腐败大法官霍克");
        if (scan.SetsBool("BaseGame.Reform_Law_Honorary_Default", true))
            return GuideVerdict.Rec("保留荣誉议员，最稳妥保住格洛丽亚修宪票");
        if (scan.SetsBool("BaseGame.Reform_Law_Honorary_NoImmunity", true))
            return GuideVerdict.Good("取消豁免权可依法审判索尔（微降保守票）");
        if (scan.SetsBool("BaseGame.Reform_Law_Honorary_Abolished", true))
            return GuideVerdict.Warn("彻底废除荣誉议员会激怒格洛丽亚");
        if (scan.SetsBool("BaseGame.Reform_Law_Honorary_Presidents", true))
            return GuideVerdict.Warn("授予历任总统偏离民主线");

        // 3. War Room live detection (calling allies & rushing Thornbourgh in Phase 2!)
        if (scan.SetsBool("BaseGame.Rumburg_AlliesCalledToWar", true))
            return GuideVerdict.Rec("召唤盟友参战！卫国战争必胜关键");
        if (scan.SceneName == "SnO_RumburgWarPlans")
        {
            if (text.Contains("索恩堡") || text.Contains("Thornbourgh") || text.Contains("首都"))
                return GuideVerdict.Rec("必胜第二阶段：直捣首都索恩堡！");
            if (text.Contains("莱斯皮亚") && (text.Contains("侧翼") || text.Contains("掩护") || text.Contains("支援")))
                return GuideVerdict.Rec("让莱斯皮亚掩护我军侧翼！");
            if (text.Contains("阿格诺利亚") && (text.Contains("多姆") || text.Contains("牵制") || text.Contains("进攻")))
                return GuideVerdict.Rec("让阿格诺利亚牵制多姆方向！");
        }

        // 4. Positive route milestones
        if (scan.SetsBool("BaseGame.Reform_Reform_Isabel_Convinced", true)
            || scan.SetsBool("BaseGame.Reform_Gloria_Convinced", true)
            || scan.SetsBool("BaseGame.Reform_Albin_Convinced", true)
            || scan.SetsBool("BaseGame.Reform_Reform_PFJP_Convinced", true))
            return GuideVerdict.Rec("成功争取关键修宪支持！");
        if (scan.SetsBool("BaseGame.Lespia_Alliance", true) || scan.SetsBool("BaseGame.Agnolia_Alliance", true))
            return GuideVerdict.Rec("缔结军事同盟，卫国战争稳操胜券");
        if (scan.SetsBool("BaseGame.Lespia_TradeDeal", true) || scan.SetsBool("BaseGame.Agnolia_TradeDeal", true))
            return GuideVerdict.Rec("签署贸易协定，助力经济大复苏");

        // 5. Only flag severe unrest / family hurt (keep pure flavor dialogue clean!)
        int monica = scan.SumDelta("BaseGame.Relations_Monica_Opinion");
        int franc = scan.SumDelta("BaseGame.Relations_Franc_Opinion");
        if (monica <= -2 || franc <= -2)
            return GuideVerdict.Warn("明显伤害家人感情");
        int unrest = scan.SumDelta("BaseGame.Country_Unrest");
        if (unrest >= 2)
            return GuideVerdict.Warn("大幅加剧国内动荡");

        return GuideVerdict.None;
    }

    internal static List<(string label, bool done)> GetMilestones()
    {
        return new List<(string, bool)>
        {
            ("确立民主改革主线", LiveState.TryGetBool("BaseGame.Reform_Reformist_Path", out bool b1) && b1),
            ("军费增加 + 军队现代化精兵", (LiveState.TryGetBool("BaseGame.Turn05_SnO_Military_IncreaseQuality", out bool b2a) && b2a) && (LiveState.TryGetBool("BaseGame.Turn06_SnO_Conscription_Removed", out bool b2b) && b2b)),
            ("成立反腐警察 (ACP) 查守旧派", LiveState.TryGetBool("BaseGame.Policy_Law_AntiCorruptionPolice", out bool b3) && b3),
            ("民主宪法通过议会与最高法院", LiveState.TryGetBool("BaseGame.Reform_Reform_Court_Success", out bool b4) && b4),
            ("缔结阿格诺利亚 / 莱斯皮亚盟约", (LiveState.TryGetBool("BaseGame.Agnolia_Alliance", out bool b5a) && b5a) || (LiveState.TryGetBool("BaseGame.Lespia_Alliance", out bool b5b) && b5b)),
            ("达成布尔德民族和解", (LiveState.TryGetBool("BaseGame.Situation_Law_BludishReconciliation", out bool b6a) && b6a) || (LiveState.TryGetBool("BaseGame.Policy_Law_MinorityRights", out bool b6b) && b6b)),
            ("卫国战争击溃伦堡大获全胜", LiveState.TryGetBool("BaseGame.Ending_RumburgWarWin", out bool b7) && b7),
        };
    }
}
