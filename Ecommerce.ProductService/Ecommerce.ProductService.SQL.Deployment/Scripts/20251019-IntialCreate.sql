
-- CreateTable
CREATE TABLE "public"."Products" (
    "id" uuid NOT NULL DEFAULT gen_random_uuid(),
    "name" TEXT NOT NULL,
    "short_description" TEXT NOT NULL,
    "description" TEXT NOT NULL,
    "price" NUMERIC(10,2) NOT NULL,
    "sizes" TEXT[],
    "colors" TEXT[],
    "images" JSONB NOT NULL,
    "created_date" TIMESTAMP(6) without time zone Not Null,
    "created_by"  VARCHAR(50) NOT NULL,
    "updated_date" TIMESTAMP(6) without time zone Not Null,
    "updated_by" VARCHAR(50) NOT NULL,
    "category_slug" VARCHAR(50) NOT NULL,

    CONSTRAINT "Product_pkey" PRIMARY KEY ("id")
);

-- CreateTable
CREATE TABLE "public"."Categories" (
    "id" SERIAL NOT NULL,
    "name" VARCHAR(300) NOT NULL,
    "slug" VARCHAR(50) NOT NULL,

    CONSTRAINT "Category_pkey" PRIMARY KEY ("id")
);

-- CreateIndex
CREATE UNIQUE INDEX "Category_slug_key" ON "public"."Categories"("slug");

-- AddForeignKey
ALTER TABLE "public"."Products" ADD CONSTRAINT "Product_categorySlug_fkey" FOREIGN KEY ("category_slug") REFERENCES "public"."Categories"("slug") ON DELETE RESTRICT ON UPDATE CASCADE;