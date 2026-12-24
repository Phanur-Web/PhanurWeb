using PhanurWeb.DTOs;

namespace PhanurWeb.Data
{
    public record PostSeed(
        PostListItemDto Item,
        string Status
        );

    public class BlogData
    {
        public IReadOnlyList<CategoryDto> Categories { get; } = [];

        public IReadOnlyList<PostSeed> Posts { get; } = [];

        public BlogData(IWebHostEnvironment environment)
        {
            if (!environment.IsDevelopment())
            {
                return;
            }

            //本地开发测试时间，并非真实发布日期
            var sampleTime = new DateTime(
                2026, 12, 10, 10, 0, 0,
                DateTimeKind.Utc
                );

            Categories = new List<CategoryDto>
            {
                new(
                    1,
                    "数字空间",
                    "digital-space",
                    "博客建设、知识管理与数字资产组织。",
                    null,
                    sampleTime,
                    sampleTime
                ),

                new(
                    2,
                    "数学教学",
                    "mathematics",
                    "数学的轻量化表达、直观教学与交互学习。",
                    null,
                    sampleTime,
                    sampleTime
                ),

                new(
                    3,
                    "饮食与生活科学",
                    "life-science",
                    "饮食操作系统与日常生活中的科学思考。",
                    null,
                    sampleTime,
                    sampleTime
                ),

                new(
                    4,
                    "互联网工程",
                    "internet-engineering",
                    "Web、网络、服务器、软件与数据系统。",
                    null,
                    sampleTime,
                    sampleTime
                ),

                new(
                    5,
                    "原创艺术与哲学",
                    "art-philosophy",
                    "原创故事、科幻艺术、世界观与哲学思考。",
                    null,
                    sampleTime,
                    sampleTime
                ),

                new(
                    6,
                    "个人项目",
                    "projects",
                    "个人实践、工程过程、成果与项目复盘。",
                    null,
                    sampleTime,
                    sampleTime
                )
            };

            Posts = new List<PostSeed>
            {
                MakePost(
                    1,
                    1,
                    "Phanur的数字空间",
                    "personal-digital-space",
                    "关于个人数字资产组织与知识管理的思考。"
                ),

                MakePost(
                    2,
                    2,
                    "数学的轻量化学习",
                    "lightweight-mathematics",
                    "探索降低数学知识学习成本的方法。"
                ),

                MakePost(
                    3,
                    3,
                    "饮食操作系统",
                    "diet-operating-system",
                    "以系统工程思维重新组织日常饮食。"
                ),

                MakePost(
                    4,
                    4,
                    "互联网工程个人探索",
                    "web-engineering",
                    "从静态网页延伸至服务器、网络与数据系统。"
                ),

                MakePost(
                    5,
                    6,
                    "个人项目与实践档案",
                    "personal-project-records",
                    "记录个人项目从构想到实践的工程过程。"
                )
            };

            PostSeed MakePost(
                int id,
                int categoryId,
                string title,
                string slug,
                string summary)
            {
                return new PostSeed(
                    new PostListItemDto(
                        id,
                        title,
                        slug,
                        summary,
                        "domain-introduction",
                        categoryId,
                        null,
                        sampleTime,
                        sampleTime,
                        null
                    ),
                    "published"
                );
            }
        }
    }
}
